using MedicostReact.Server.DTOs.Request;
using MedicostReact.Server.DTOs.Response;

namespace MedicostReact.Server.Repositories
{
    public interface IRoleRepository

    {
        #region Dashboard
        Task<DashboardResponseDto> GetDashboardAsync();

        #endregion

        #region Role CRUD
        Task<bool> CreateRoleAsync(RoleRequestDto request);
        Task<bool> UpdateRoleAsync(RoleRequestDto request);
        Task<bool> DeleteRoleAsync(string id);
        Task<List<RoleResponseDto>> GetRolesAsync();
        Task<List<PageResponseDto>> GetPagesAsync();
        #endregion

        #region Client CRUD
        Task<bool> CreateClientAsync(ClientRequestDto request);
        Task<bool> UpdateClientAsync(ClientRequestDto request);
        Task<bool> DeleteClientAsync(string clientId);
        Task<List<ClientResponseDto>> GetClientsAsync();
        Task<bool> EmailExistsAsync(string email);
        Task<bool> MobileExistsAsync(string mobile);
        Task<ClientRequestDto?> GetClientByEmailAsync(string email);

        #endregion

        #region Service Category CRUD
        Task<bool> CreateServiceCategoryAsync(ServiceCategoryRequestDto request);
        Task<bool> UpdateServiceCategoryAsync(ServiceCategoryRequestDto request);
        Task<bool> DeleteServiceCategoryAsync(string id);
        Task<List<ServiceCategoryResponseDto>> GetServiceCategoriesAsync();
        #endregion

        #region Service CRUD
        Task<bool> CreateServiceAsync(ServiceRequestDto request);
        Task<bool> UpdateServiceAsync(ServiceRequestDto request);
        Task<bool> DeleteServiceAsync(string id);
        Task<List<ServiceResponseDto>> GetServicesAsync();
        #endregion

        #region Client Service CRUD
        Task<bool> CreateClientServiceAsync(ClientServiceRequestDto request);
        Task<bool> UpdateClientServiceAsync(ClientServiceRequestDto request);
        Task<bool> DeleteClientServiceAsync(string id);
        Task<List<ClientServiceResponseDto>> GetClientServicesAsync();
        #endregion

        #region Package CRUD
        Task<bool> CreatePackageAsync(PackageRequestDto request);
        Task<bool> UpdatePackageAsync(PackageRequestDto request);
        Task<bool> DeletePackageAsync(string id);
        Task<List<PackageResponseDto>> GetPackagesAsync();
        #endregion

        #region Inquiry CRUD

        Task<bool> CreateInquiryAsync(InquiryRequestDto request);
        Task<bool> UpdateInquiryStatusAsync(int inquiryId, int status);
        Task<List<InquiryResponseDto>> GetInquiriesAsync();
        Task<InquiryResponseDto?> GetInquiryByIdAsync(int inquiryId);
        Task<List<InquiryResponseDto>> GetInquiriesByClientIdAsync(int clientId);

        #endregion

        #region Lead CRUD

        Task<bool> CreateLeadAsync(LeadRequestDto request);
        Task<bool> UpdateLeadStatusAsync(int leadId, int status);
        Task<List<LeadResponseDto>> GetLeadsAsync();
        Task<LeadResponseDto?> GetLeadByIdAsync(int leadId);
        Task<bool> DeleteLeadAsync(int leadId);
        Task<List<LeadResponseDto>> GetLeadsByStatusAsync(int status);
        Task<List<LeadResponseDto>> GetLeadsByHospitalAsync(int hospitalId);

        #endregion

        #region Estimate CRUD
        //Task<bool> CreateEstimateAsync(EstimateRequestDto request);
        Task<int> CreateEstimateAsync(EstimateRequestDto request);
        Task<List<EstimateResponseDto>> GetEstimatesAsync();
        Task<EstimateResponseDto?> GetEstimateByIdAsync(int estimateId);
        Task<List<EstimateResponseDto>> GetEstimatesByLeadIdAsync(int leadId);
        Task<bool> UpdateEstimateStatusAsync(int estimateId, int status);
        Task<bool> DeleteEstimateAsync(int estimateId);
        Task<List<EstimateResponseDto>> GetEstimatesByStatusAsync(int status);
        Task<int> GetHospitalUserIdAsync(int hospitalId);

        #endregion

        #region Commission CRUD
        Task<bool> CreateCommissionAsync(CommissionRequestDto request);
        Task<List<CommissionResponseDto>> GetCommissionsAsync();
        Task<bool> UpdateCommissionStatusAsync(int commissionId, int status);
        Task<bool> DeleteCommissionAsync(int commissionId);
        Task<CommissionResponseDto?> GetCommissionByIdAsync(int commissionId);
        Task<List<CommissionResponseDto>> GetCommissionsByLeadIdAsync(int leadId);

        #endregion

        #region Lead Notes

        Task<bool> CreateLeadNoteAsync(LeadNoteRequestDto request);
        Task<List<LeadNoteResponseDto>> GetLeadNotesAsync(int leadId);
        Task<bool> DeleteLeadNoteAsync(int noteId);

        #endregion

        #region Medical Documents
        Task<bool> UploadMedicalDocumentAsync(MedicalDocumentUploadRequestDto request);
        Task<List<MedicalDocumentResponseDto>> GetMedicalDocumentsAsync(int? inquiryId);
        Task<MedicalDocumentResponseDto?> GetMedicalDocumentByIdAsync(int documentId);
        Task<bool> ReviewMedicalDocumentAsync(MedicalDocumentReviewRequestDto request);
        Task<bool> DeleteMedicalDocumentAsync(int documentId);

        #endregion

        #region Hospital Assignment

        Task<bool> AssignHospitalAsync(HospitalAssignmentRequestDto request);
        Task<List<HospitalAssignmentResponseDto>> GetHospitalAssignmentsAsync(int? leadId, int? hospitalId);
        Task<bool> UpdateHospitalAssignmentAsync(HospitalAssignmentRequestDto request);
        Task<bool> DeleteHospitalAssignmentAsync(int assignmentId);

        #endregion

        #region Procedure CRUD

        Task<bool> CreateProcedureAsync(ProcedureRequestDto request);
        Task<bool> UpdateProcedureAsync(ProcedureRequestDto request);
        Task<bool> DeleteProcedureAsync(int procedureId);
        Task<List<ProcedureResponseDto>> GetProceduresAsync();
        Task<ProcedureResponseDto?> GetProcedureByIdAsync(int procedureId);

        #endregion

        #region Procedure Inclusion

        Task<bool> CreateProcedureInclusionAsync(ProcedureInclusionRequestDto request);
        Task<bool> UpdateProcedureInclusionAsync(ProcedureInclusionRequestDto request);
        Task<bool> DeleteProcedureInclusionAsync(int inclusionId);
        Task<List<ProcedureInclusionResponseDto>> GetProcedureInclusionsAsync(int procedureId);

        #endregion

        #region Procedure Exclusion

        Task<bool> CreateProcedureExclusionAsync(ProcedureExclusionRequestDto request);
        Task<bool> UpdateProcedureExclusionAsync(ProcedureExclusionRequestDto request);
        Task<bool> DeleteProcedureExclusionAsync(int exclusionId);
        Task<List<ProcedureExclusionResponseDto>> GetProcedureExclusionsAsync(int procedureId);

        #endregion

        #region Procedure FAQ

        Task<bool> CreateProcedureFaqAsync(ProcedureFaqRequestDto request);
        Task<bool> UpdateProcedureFaqAsync(ProcedureFaqRequestDto request);
        Task<bool> DeleteProcedureFaqAsync(int faqId);
        Task<List<ProcedureFaqResponseDto>> GetProcedureFaqsAsync(int procedureId);

        #endregion

        #region Hospital Procedure Mapping

        Task<bool> CreateHospitalProcedureMappingAsync(HospitalProcedureMappingRequestDto request);
        Task<bool> DeleteHospitalProcedureMappingAsync(int mappingId);
        Task<List<HospitalProcedureMappingResponseDto>> GetHospitalProcedureMappingsAsync();

        #endregion

        #region Notification
        Task<bool> CreateNotificationAsync(NotificationRequestDto request);
        Task<List<NotificationResponseDto>> GetNotificationsAsync(int userId);
        Task<bool> MarkNotificationReadAsync(int notificationId);

        #endregion

        #region Package Moderation
        Task<bool> CreatePackageModerationAsync(int packageId);
        Task<bool> ReviewPackageModerationAsync(PackageModerationRequestDto request);
        Task<List<PackageModerationResponseDto>> GetPackageModerationsAsync();
        #endregion

        #region Hospital Management
        Task<bool> CreateHospitalAsync(HospitalCreateRequestDto request);
        Task<bool> UpdateHospitalAsync(HospitalCreateRequestDto request);
        Task<bool> SetHospitalVerificationAsync(int hospitalId, bool isVerified);
        Task<bool> SetHospitalStatusAsync(int hospitalId, bool isActive);
        Task<List<HospitalAdminResponseDto>> GetHospitalsAsync();
        Task<HospitalAdminResponseDto?> GetHospitalByIdAsync(int hospitalId);
        Task<HospitalPerformanceDto?> GetHospitalPerformanceAsync(int hospitalId);

        #endregion
    }
}