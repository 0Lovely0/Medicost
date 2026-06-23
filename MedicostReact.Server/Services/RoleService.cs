using MedicostReact.Server.DTOs.Request;
using MedicostReact.Server.DTOs.Response;
using MedicostReact.Server.Helpers;
using MedicostReact.Server.Repositories;

namespace MedicostReact.Server.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        private readonly FileUploadHelper _fileUploadHelper;
        private readonly INotificationEventService _notifEvent;

        public RoleService(
            IRoleRepository roleRepository,
            FileUploadHelper fileUploadHelper,
            INotificationEventService notifEvent)
        {
            _roleRepository = roleRepository;
            _fileUploadHelper = fileUploadHelper;
            _notifEvent = notifEvent;
        }


        #region Dashboard
        public Task<DashboardResponseDto> GetDashboardAsync()
            => _roleRepository.GetDashboardAsync();

        #endregion

        #region Role CRUD

        public Task<bool> CreateRoleAsync(RoleRequestDto request)
            => _roleRepository.CreateRoleAsync(request);

        public Task<bool> UpdateRoleAsync(RoleRequestDto request)
            => _roleRepository.UpdateRoleAsync(request);

        public Task<bool> DeleteRoleAsync(string id)
            => _roleRepository.DeleteRoleAsync(id);

        public Task<List<RoleResponseDto>> GetRolesAsync()
            => _roleRepository.GetRolesAsync();

        public async Task<List<PageResponseDto>> GetPagesAsync()
            => await _roleRepository.GetPagesAsync();

        #endregion

        #region Client CRUD

        public Task<bool> CreateClientAsync(ClientRequestDto request)
            => _roleRepository.CreateClientAsync(request);

        public async Task<bool> UpdateClientAsync(ClientRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.ClientId))
                throw new Exception("Client Id is required");

            var existingClient = await _roleRepository.GetClientByEmailAsync(request.Email);

            if (existingClient != null && existingClient.ClientId != request.ClientId)
                throw new Exception("Email already exists");

            return await _roleRepository.UpdateClientAsync(request);
        }

        public Task<bool> DeleteClientAsync(string clientId)
            => _roleRepository.DeleteClientAsync(clientId);

        public Task<List<ClientResponseDto>> GetClientsAsync()
            => _roleRepository.GetClientsAsync();

        public Task<bool> EmailExistsAsync(string email)
            => _roleRepository.EmailExistsAsync(email);

        public Task<bool> MobileExistsAsync(string mobile)
            => _roleRepository.MobileExistsAsync(mobile);

        #endregion

        #region Service Category CRUD

        public Task<bool> CreateServiceCategoryAsync(ServiceCategoryRequestDto request)
            => _roleRepository.CreateServiceCategoryAsync(request);

        public Task<bool> UpdateServiceCategoryAsync(ServiceCategoryRequestDto request)
            => _roleRepository.UpdateServiceCategoryAsync(request);

        public Task<bool> DeleteServiceCategoryAsync(string id)
            => _roleRepository.DeleteServiceCategoryAsync(id);

        public Task<List<ServiceCategoryResponseDto>> GetServiceCategoriesAsync()
            => _roleRepository.GetServiceCategoriesAsync();

        #endregion

        #region Service CRUD

        public Task<bool> CreateServiceAsync(ServiceRequestDto request)
            => _roleRepository.CreateServiceAsync(request);

        public Task<bool> UpdateServiceAsync(ServiceRequestDto request)
            => _roleRepository.UpdateServiceAsync(request);

        public Task<bool> DeleteServiceAsync(string id)
            => _roleRepository.DeleteServiceAsync(id);

        public Task<List<ServiceResponseDto>> GetServicesAsync()
            => _roleRepository.GetServicesAsync();

        #endregion

        #region Client Service CRUD

        public Task<bool> CreateClientServiceAsync(ClientServiceRequestDto request)
            => _roleRepository.CreateClientServiceAsync(request);

        public Task<bool> UpdateClientServiceAsync(ClientServiceRequestDto request)
            => _roleRepository.UpdateClientServiceAsync(request);

        public Task<bool> DeleteClientServiceAsync(string id)
            => _roleRepository.DeleteClientServiceAsync(id);

        public Task<List<ClientServiceResponseDto>> GetClientServicesAsync()
            => _roleRepository.GetClientServicesAsync();

        #endregion

        #region Package CRUD

        public Task<bool> CreatePackageAsync(PackageRequestDto request)
            => _roleRepository.CreatePackageAsync(request);

        public Task<bool> UpdatePackageAsync(PackageRequestDto request)
            => _roleRepository.UpdatePackageAsync(request);

        public Task<bool> DeletePackageAsync(string id)
            => _roleRepository.DeletePackageAsync(id);

        public Task<List<PackageResponseDto>> GetPackagesAsync()
            => _roleRepository.GetPackagesAsync();

        #endregion

        #region Inquiry CRUD

        public Task<bool> CreateInquiryAsync(InquiryRequestDto request)
            => _roleRepository.CreateInquiryAsync(request);
        public Task<bool> UpdateInquiryStatusAsync(int inquiryId, int status)
            => _roleRepository.UpdateInquiryStatusAsync(inquiryId, status);
        public Task<List<InquiryResponseDto>> GetInquiriesAsync()
            => _roleRepository.GetInquiriesAsync();
        public Task<InquiryResponseDto?> GetInquiryByIdAsync(int inquiryId)
             => _roleRepository.GetInquiryByIdAsync(inquiryId);
        public Task<List<InquiryResponseDto>> GetInquiriesByClientIdAsync(int clientId)
            => _roleRepository.GetInquiriesByClientIdAsync(clientId);

        #endregion

        #region Lead CRUD
        public async Task<bool> CreateLeadAsync(LeadRequestDto request)
        {
            var result = await _roleRepository.CreateLeadAsync(request);

            if (result && request.HospitalId.HasValue)
            {
                await _notifEvent.OnLeadAssignedAsync(
                    assignedToUserId: request.HospitalId.Value,
                    leadId: request.InquiryId,
                    patientName: request.Remarks ?? "New Patient"
                );
            }

            return result;
        }
        public Task<bool> UpdateLeadStatusAsync(int leadId, int status)
            => _roleRepository.UpdateLeadStatusAsync(leadId, status);
        public Task<List<LeadResponseDto>> GetLeadsAsync()
            => _roleRepository.GetLeadsAsync();
        public Task<bool> DeleteLeadAsync(int leadId)
           => _roleRepository.DeleteLeadAsync(leadId);
        public Task<LeadResponseDto?> GetLeadByIdAsync(int leadId)
            => _roleRepository.GetLeadByIdAsync(leadId);
        public Task<List<LeadResponseDto>> GetLeadsByStatusAsync(int status)
           => _roleRepository.GetLeadsByStatusAsync(status);
        public Task<List<LeadResponseDto>> GetLeadsByHospitalAsync(int hospitalId)
            => _roleRepository.GetLeadsByHospitalAsync(hospitalId);

        #endregion

        #region Estimate CRUD
        public async Task<bool> CreateEstimateAsync(EstimateRequestDto request)
        {
            var newEstimateId = await _roleRepository.CreateEstimateAsync(request);

            if (newEstimateId > 0)
            {
                var lead = await _roleRepository.GetLeadByIdAsync(request.LeadId);

                if (lead?.HospitalId.HasValue == true)
                {
                    var hospitalUserId = await _roleRepository.GetHospitalUserIdAsync(lead.HospitalId.Value);

                    if (hospitalUserId > 0)
                    {
                        await _notifEvent.OnEstimateCreatedAsync(
                            hospitalUserId: hospitalUserId,
                            estimateId: newEstimateId,
                            packageName: request.Remarks ?? "New Estimate"
                        );
                    }
                }
            }

            return newEstimateId > 0; // ✅ bool return
        }
        public Task<List<EstimateResponseDto>> GetEstimatesAsync()
            => _roleRepository.GetEstimatesAsync();
        public Task<bool> UpdateEstimateStatusAsync(int estimateId, int status)
            => _roleRepository.UpdateEstimateStatusAsync(estimateId, status);
        public Task<bool> DeleteEstimateAsync(int estimateId)
            => _roleRepository.DeleteEstimateAsync(estimateId);
        public Task<EstimateResponseDto?> GetEstimateByIdAsync(int estimateId)
            => _roleRepository.GetEstimateByIdAsync(estimateId);
        public Task<List<EstimateResponseDto>> GetEstimatesByLeadIdAsync(int leadId)
            => _roleRepository.GetEstimatesByLeadIdAsync(leadId);
        public Task<List<EstimateResponseDto>> GetEstimatesByStatusAsync(int status)
            => _roleRepository.GetEstimatesByStatusAsync(status);

        #endregion

        #region Commission CRUD

        public Task<bool> CreateCommissionAsync(CommissionRequestDto request)
            => _roleRepository.CreateCommissionAsync(request);
        public Task<List<CommissionResponseDto>> GetCommissionsAsync()
            => _roleRepository.GetCommissionsAsync();
        public Task<bool> UpdateCommissionStatusAsync(int commissionId, int status)
            => _roleRepository.UpdateCommissionStatusAsync(commissionId, status);
        public Task<bool> DeleteCommissionAsync(int commissionId)
            => _roleRepository.DeleteCommissionAsync(commissionId);
        public Task<CommissionResponseDto?> GetCommissionByIdAsync(int commissionId)
            => _roleRepository.GetCommissionByIdAsync(commissionId);
        public Task<List<CommissionResponseDto>> GetCommissionsByLeadIdAsync(int leadId)
            => _roleRepository.GetCommissionsByLeadIdAsync(leadId);

        #endregion

        #region Lead Notes

        public Task<bool> CreateLeadNoteAsync(LeadNoteRequestDto request)
            => _roleRepository.CreateLeadNoteAsync(request);
        public Task<List<LeadNoteResponseDto>> GetLeadNotesAsync(int leadId)
           => _roleRepository.GetLeadNotesAsync(leadId);
        public Task<bool> DeleteLeadNoteAsync(int noteId)
            => _roleRepository.DeleteLeadNoteAsync(noteId);

        #endregion

        #region Medical Documents
        public async Task<bool> UploadMedicalDocumentAsync(MedicalDocumentUploadRequestDto request)
        {
            if (request.File == null)
                throw new Exception("Medical document is required.");

            request.FileUrl = await _fileUploadHelper.SaveFileAsync(request.File, "medical-documents");
            return await _roleRepository.UploadMedicalDocumentAsync(request);
        }
        public Task<List<MedicalDocumentResponseDto>> GetMedicalDocumentsAsync(int? inquiryId)
           => _roleRepository.GetMedicalDocumentsAsync(inquiryId);
        public Task<MedicalDocumentResponseDto?> GetMedicalDocumentByIdAsync(int documentId)
            => _roleRepository.GetMedicalDocumentByIdAsync(documentId);
        public Task<bool> ReviewMedicalDocumentAsync(MedicalDocumentReviewRequestDto request)
            => _roleRepository.ReviewMedicalDocumentAsync(request);
        public Task<bool> DeleteMedicalDocumentAsync(int documentId)
            => _roleRepository.DeleteMedicalDocumentAsync(documentId);

        #endregion

        #region Hospital Assignment

        public Task<bool> AssignHospitalAsync(HospitalAssignmentRequestDto request)
            => _roleRepository.AssignHospitalAsync(request);

        public Task<List<HospitalAssignmentResponseDto>> GetHospitalAssignmentsAsync(int? leadId, int? hospitalId)
            => _roleRepository.GetHospitalAssignmentsAsync(leadId, hospitalId);

        public Task<bool> UpdateHospitalAssignmentAsync(HospitalAssignmentRequestDto request)
            => _roleRepository.UpdateHospitalAssignmentAsync(request);

        public Task<bool> DeleteHospitalAssignmentAsync(int assignmentId)
            => _roleRepository.DeleteHospitalAssignmentAsync(assignmentId);

        #endregion

        #region Procedure CRUD

        public Task<bool> CreateProcedureAsync(ProcedureRequestDto request)
            => _roleRepository.CreateProcedureAsync(request);
        public Task<bool> UpdateProcedureAsync(ProcedureRequestDto request)
            => _roleRepository.UpdateProcedureAsync(request);
        public Task<bool> DeleteProcedureAsync(int procedureId)
            => _roleRepository.DeleteProcedureAsync(procedureId);
        public Task<List<ProcedureResponseDto>> GetProceduresAsync()
            => _roleRepository.GetProceduresAsync();
        public Task<ProcedureResponseDto?> GetProcedureByIdAsync(int procedureId)
            => _roleRepository.GetProcedureByIdAsync(procedureId);

        #endregion

        #region Procedure Inclusion
        public Task<bool> CreateProcedureInclusionAsync(ProcedureInclusionRequestDto request)
        => _roleRepository.CreateProcedureInclusionAsync(request);

        public Task<bool> UpdateProcedureInclusionAsync(ProcedureInclusionRequestDto request)
        => _roleRepository.UpdateProcedureInclusionAsync(request);

        public Task<bool> DeleteProcedureInclusionAsync(int inclusionId)
        => _roleRepository.DeleteProcedureInclusionAsync(inclusionId);

        public Task<List<ProcedureInclusionResponseDto>> GetProcedureInclusionsAsync(int procedureId)
        => _roleRepository.GetProcedureInclusionsAsync(procedureId);

        #endregion

        #region Procedure Exclusion
        public Task<bool> CreateProcedureExclusionAsync(ProcedureExclusionRequestDto request)
        => _roleRepository.CreateProcedureExclusionAsync(request);

        public Task<bool> UpdateProcedureExclusionAsync(ProcedureExclusionRequestDto request)
        => _roleRepository.UpdateProcedureExclusionAsync(request);

        public Task<bool> DeleteProcedureExclusionAsync(int exclusionId)
        => _roleRepository.DeleteProcedureExclusionAsync(exclusionId);

        public Task<List<ProcedureExclusionResponseDto>> GetProcedureExclusionsAsync(int procedureId)
        => _roleRepository.GetProcedureExclusionsAsync(procedureId);

        #endregion

        #region Procedure FAQ

        public Task<bool> CreateProcedureFaqAsync(ProcedureFaqRequestDto request)
        => _roleRepository.CreateProcedureFaqAsync(request);

        public Task<bool> UpdateProcedureFaqAsync(ProcedureFaqRequestDto request)
        => _roleRepository.UpdateProcedureFaqAsync(request);

        public Task<bool> DeleteProcedureFaqAsync(int faqId)
        => _roleRepository.DeleteProcedureFaqAsync(faqId);

        public Task<List<ProcedureFaqResponseDto>> GetProcedureFaqsAsync(int procedureId)
        => _roleRepository.GetProcedureFaqsAsync(procedureId);

        #endregion

        #region Hospital Procedure Mapping

        public Task<bool> CreateHospitalProcedureMappingAsync(HospitalProcedureMappingRequestDto request)
        => _roleRepository.CreateHospitalProcedureMappingAsync(request);

        public Task<bool> DeleteHospitalProcedureMappingAsync(int mappingId)
        => _roleRepository.DeleteHospitalProcedureMappingAsync(mappingId);

        public Task<List<HospitalProcedureMappingResponseDto>> GetHospitalProcedureMappingsAsync()
        => _roleRepository.GetHospitalProcedureMappingsAsync();

        #endregion

        #region Notification
        public Task<bool> CreateNotificationAsync(NotificationRequestDto request)
            => _roleRepository.CreateNotificationAsync(request);
        public Task<List<NotificationResponseDto>> GetNotificationsAsync(int userId)
            => _roleRepository.GetNotificationsAsync(userId);
        public Task<bool> MarkNotificationReadAsync(int notificationId)
            => _roleRepository.MarkNotificationReadAsync(notificationId);

        #endregion

        #region Package Moderation

        public Task<bool> CreatePackageModerationAsync(int packageId)
            => _roleRepository.CreatePackageModerationAsync(packageId);
        public async Task<bool> ReviewPackageModerationAsync(PackageModerationRequestDto request)
        {
            // Pehle hospital user fetch karo
            var moderations = await _roleRepository.GetPackageModerationsAsync();
            var package = moderations.FirstOrDefault(x => x.PackageId == request.PackageId);
            int hospitalUserId = package?.HospitalUserId ?? 0;

            var result = await _roleRepository.ReviewPackageModerationAsync(request);

            if (result && hospitalUserId > 0)
            {
                switch (request.Status)
                {
                    case "Approved":
                        await _notifEvent.OnPackageApprovedAsync(
                            hospitalUserId,
                            request.PackageId,
                            package?.PackageName ?? "Package");
                        break;

                    case "Rejected":
                        await _notifEvent.OnPackageRejectedAsync(
                            hospitalUserId,
                            request.PackageId,
                            request.Remarks ?? "No reason provided");
                        break;

                    case "NeedsRevision":
                        await _notifEvent.OnPackageRevisionAsync(
                            hospitalUserId,
                            request.PackageId,
                            request.Remarks ?? "No remarks provided");
                        break;
                }
            }

            return result;
        }

        public Task<List<PackageModerationResponseDto>>
            GetPackageModerationsAsync()
            => _roleRepository.GetPackageModerationsAsync();

        #endregion

        #region Hospital Management
        public Task<bool> CreateHospitalAsync(HospitalCreateRequestDto request)
            => _roleRepository.CreateHospitalAsync(request);

        public Task<bool> UpdateHospitalAsync(HospitalCreateRequestDto request)
            => _roleRepository.UpdateHospitalAsync(request);

        public Task<bool> SetHospitalVerificationAsync(int hospitalId, bool isVerified)
            => _roleRepository.SetHospitalVerificationAsync(hospitalId, isVerified);

        public Task<bool> SetHospitalStatusAsync(int hospitalId, bool isActive)
            => _roleRepository.SetHospitalStatusAsync(hospitalId, isActive);

        public Task<List<HospitalAdminResponseDto>> GetHospitalsAsync()
            => _roleRepository.GetHospitalsAsync();

        public Task<HospitalAdminResponseDto?> GetHospitalByIdAsync(int hospitalId)
            => _roleRepository.GetHospitalByIdAsync(hospitalId);
        public Task<HospitalPerformanceDto?> GetHospitalPerformanceAsync(int hospitalId)
            => _roleRepository.GetHospitalPerformanceAsync(hospitalId);

        #endregion

    }
}