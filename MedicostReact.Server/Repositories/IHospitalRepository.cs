using MedicostReact.Server.DTOs.Response;
using MedicostReact.Server.DTOs.Request;
using static MedicostReact.Server.DTOs.Request.HospitalRequest;
using static MedicostReact.Server.DTOs.Response.HospitalResponse;

namespace MedicostReact.Server.Repositories
{
    public interface IHospitalRepository
    {
        Task<DashboardDto> GetDashboardAsync(int hospitalId);
        Task<List<AssignedProcedureDto>> GetAssignedProceduresAsync(int hospitalId);
        Task<List<AssignedLeadDto>> GetAssignedLeadsAsync(int hospitalId);
        Task<bool> RespondToLeadAsync(int hospitalId, HospitalLeadRespondRequestDto request);

        // Package Pricing
        Task<bool> SubmitPackagePriceAsync(HospitalPackagePricingRequestDto request);
        Task<bool> UpdatePackagePriceAsync(HospitalPackagePricingRequestDto request);
        Task<List<HospitalPackageResponseDto>> GetMyPackagesAsync(int hospitalId);   // List, not IEnumerable
        Task<HospitalPackageResponseDto?> GetPackageByIdAsync(int hospitalId, int packageId);
        Task<bool> ResubmitPackageAsync(int hospitalId, int packageId);

        // Profile
        Task<HospitalProfileResponseDto?> GetProfileAsync(int hospitalId);
        Task<bool> UpdateProfileAsync(HospitalProfileUpdateRequestDto request);

        // Notifications
        Task<List<HospitalResponse.NotificationResponseDto>> GetNotificationsAsync(int hospitalId);  // fully qualified + List
        Task<bool> MarkNotificationReadAsync(int hospitalId, int notificationId);
    }
}