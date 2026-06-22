using MedicostReact.Server.DTOs.Response;
using MedicostReact.Server.Exceptions;
using MedicostReact.Server.Repositories;
using static MedicostReact.Server.DTOs.Request.HospitalRequest;
using static MedicostReact.Server.DTOs.Response.HospitalResponse;

namespace MedicostReact.Server.Services
{
    public class HospitalService : IHospitalService
    {
        private readonly IHospitalRepository _hospitalRepository;
        private readonly ILogger<HospitalService> _logger;

        public HospitalService(
            IHospitalRepository hospitalRepository,
            ILogger<HospitalService> logger)
        {
            _hospitalRepository = hospitalRepository;
            _logger = logger;
        }

        #region Dashboard

        public Task<DashboardDto> GetDashboardAsync(int hospitalId)
            => _hospitalRepository.GetDashboardAsync(hospitalId);

        #endregion

        #region Procedures

        public Task<List<AssignedProcedureDto>> GetAssignedProceduresAsync(int hospitalId)
            => _hospitalRepository.GetAssignedProceduresAsync(hospitalId);

        #endregion

        #region Leads

        public Task<List<AssignedLeadDto>> GetAssignedLeadsAsync(int hospitalId)
            => _hospitalRepository.GetAssignedLeadsAsync(hospitalId);

        public async Task<bool> RespondToLeadAsync(int hospitalId, HospitalLeadRespondRequestDto request)
        {
            // ✅ Status validation
            var validStatuses = new[] { "Accepted", "Rejected", "Pending" };
            if (!validStatuses.Contains(request.Status))
                throw new AppValidationException($"Invalid status. Allowed: {string.Join(", ", validStatuses)}");

            var result = await _hospitalRepository.RespondToLeadAsync(hospitalId, request);
            if (!result)
                throw new NotFoundException("Assignment not found.");

            _logger.LogInformation("Hospital {HospitalId} responded to assignment {AssignmentId}",
                hospitalId, request.AssignmentId);

            return result;
        }

        #endregion

        #region Package Pricing

        public async Task<bool> SubmitPackagePriceAsync(HospitalPackagePricingRequestDto request)
        {
            // ✅ Price validation
            if (request.MinPrice > request.MaxPrice)
                throw new AppValidationException("MinPrice cannot be greater than MaxPrice.");

            if (request.BasePrice <= 0)
                throw new AppValidationException("BasePrice must be greater than 0.");

            var result = await _hospitalRepository.SubmitPackagePriceAsync(request);
            if (!result)
                throw new AppValidationException("Failed to submit package price.");

            _logger.LogInformation("Hospital {HospitalId} submitted package for procedure {ProcedureId}",
                request.HospitalId, request.ProcedureId);

            return result;
        }

        public async Task<bool> UpdatePackagePriceAsync(HospitalPackagePricingRequestDto request)
        {
            // ✅ Price validation
            if (request.MinPrice > request.MaxPrice)
                throw new AppValidationException("MinPrice cannot be greater than MaxPrice.");

            if (request.BasePrice <= 0)
                throw new AppValidationException("BasePrice must be greater than 0.");

            var result = await _hospitalRepository.UpdatePackagePriceAsync(request);
            if (!result)
                throw new NotFoundException("Package not found or not editable.");

            _logger.LogInformation("Hospital {HospitalId} updated package {PackageId}",
                request.HospitalId, request.PackageId);

            return result;
        }

        public Task<List<HospitalPackageResponseDto>> GetMyPackagesAsync(int hospitalId)
            => _hospitalRepository.GetMyPackagesAsync(hospitalId);

        public async Task<HospitalPackageResponseDto?> GetPackageByIdAsync(int hospitalId, int packageId)
        {
            var result = await _hospitalRepository.GetPackageByIdAsync(hospitalId, packageId);
            if (result is null)
                throw new NotFoundException("Package not found.");
            return result;
        }

        public async Task<bool> ResubmitPackageAsync(int hospitalId, int packageId)
        {
            var result = await _hospitalRepository.ResubmitPackageAsync(hospitalId, packageId);
            if (!result)
                throw new AppValidationException("Cannot resubmit. Package not in NeedsRevision status.");

            _logger.LogInformation("Hospital {HospitalId} resubmitted package {PackageId}",
                hospitalId, packageId);

            return result;
        }

        #endregion

        #region Profile

        public Task<HospitalProfileResponseDto?> GetProfileAsync(int hospitalId)
            => _hospitalRepository.GetProfileAsync(hospitalId);

        public async Task<bool> UpdateProfileAsync(HospitalProfileUpdateRequestDto request)
        {
            var result = await _hospitalRepository.UpdateProfileAsync(request);
            if (!result)
                throw new NotFoundException("Hospital profile not found.");

            _logger.LogInformation("Hospital {HospitalId} updated profile.", request.HospitalId);
            return result;
        }

        #endregion

        #region Notifications

        public Task<List<HospitalResponse.NotificationResponseDto>> GetNotificationsAsync(int hospitalId)
            => _hospitalRepository.GetNotificationsAsync(hospitalId);

        public async Task<bool> MarkNotificationReadAsync(int hospitalId, int notificationId)
        {
            var result = await _hospitalRepository.MarkNotificationReadAsync(hospitalId, notificationId);
            if (!result)
                throw new NotFoundException("Notification not found.");

            return result;
        }

        #endregion
    }
}