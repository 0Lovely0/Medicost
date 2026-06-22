namespace MedicostReact.Server.DTOs.Request
{
    public class RoleRequestDto
    {
        public string? RoleId { get; set; }
        public string RoleName { get; set; }
        public string PageIds { get; set; }
        public string StaffId { get; set; }
        public string? RoleSession { get; set; }
        public string? RoleStatus { get; set; }
    }

    public class ClientRequestDto
    {
        public string? ClientId { get; set; }
        public string? ClientRole { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string? Password { get; set; }
        public string? PasswordHash { get; set; }
        public string? PasswordSalt { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public string? IsFranchise { get; set; }
        public string? PostalCode { get; set; }
        public string? RoleField1 { get; set; }
        public string? RoleField2 { get; set; }
        public string? RoleField3 { get; set; }
        public string? RoleField4 { get; set; }
        public string? RoleField5 { get; set; }
        public string? RoleField6 { get; set; }
        public string? RoleField7 { get; set; }
        public string? RoleField8 { get; set; }
        public string? RoleField9 { get; set; }
        public string? RoleField10 { get; set; }
    }

    public class ServiceCategoryRequestDto
    {
        public string? ServiceCategoryId { get; set; }
        public string ServiceCategoryName { get; set; }
        public string ServiceCategoryRole { get; set; }
        public string? Description { get; set; }
        public string? ServicesRole { get; set; }
        public string? ClientId { get; set; }
        public string? SessionId { get; set; }
        public bool Status { get; set; }
    }

    public class ServiceRequestDto
    {
        public string? ServiceId { get; set; }
        public string ServiceCategoryId { get; set; }
        public string ServiceName { get; set; }
        public string? Description { get; set; }
        public string? RoleBy { get; set; }
        public string? ClientRegistrationId { get; set; }
        public string? SessionId { get; set; }
        public bool Status { get; set; }
    }

    public class ClientServiceRequestDto
    {
        public int? ClientServiceId { get; set; }
        public int ClientRegistrationId { get; set; }
        public string ServiceCategoryId { get; set; }
        public string ServiceId { get; set; }
        public string ServiceTitle { get; set; }
        public string? Description { get; set; }
        public string? ServiceDate { get; set; }
        public bool Status { get; set; }
        public int? SessionId { get; set; }
        public string? ClosedDate { get; set; }
        public string? Image { get; set; }
    }

    public class PackageRequestDto
    {
        public string? PackageId { get; set; }
        public string ClientServiceId { get; set; }
        public string PackageName { get; set; }
        public string? Description { get; set; }
        public decimal BasePrice { get; set; }
        public string BaseCurrency { get; set; }
        public string? Duration { get; set; }
        public int CreatedBy { get; set; }
        public string? PackageDate { get; set; }
        public string? ClosedDate { get; set; }
        public string? Image { get; set; }
        public string? SessionId { get; set; }
        public string? Status { get; set; }
    }

    public class InquiryRequestDto
    {
        public int? ServiceId { get; set; }
        public int? ClientId { get; set; }
        public int? PackageId { get; set; }
        public string? Subject { get; set; }
        public string? Message { get; set; }
    }


    public class LeadRequestDto
    {
        public int LeadId { get; set; }
        public int InquiryId { get; set; }
        public int? HospitalId { get; set; }
        public int Status { get; set; }
        public string? Remarks { get; set; }
    }

    public class EstimateRequestDto
    {
        public int LeadId { get; set; }
        public int EstimateId { get; set; }
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
        public string? Currency { get; set; }
        public string? Remarks { get; set; }
        public int Status { get; set; }
    }
    public class CommissionRequestDto
    {
        public int LeadId { get; set; }
        public int CommissionId { get; set; }
        public int EstimateId { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal CommissionPercentage { get; set; }
        public string? Remarks { get; set; }
        public int Status { get; set; }
    }
    public class LeadNoteRequestDto
    {
        public int NoteId { get; set; }
        public int LeadId { get; set; }
        public string? NoteText { get; set; }
        public int CreatedBy { get; set; }
    }
    public class MedicalDocumentReviewRequestDto
    {
        public int DocumentId { get; set; }
        public string ReviewStatus { get; set; } = string.Empty;
        public string? ReviewNotes { get; set; }
        public int ReviewedBy { get; set; }
    }
    public class MedicalDocumentUploadRequestDto
    {
        public int InquiryId { get; set; }
        public string? AccessLevel { get; set; }
        public IFormFile? File { get; set; }
        public string? FileName { get; set; }
        public string? FileUrl { get; set; }
        public string? FileType { get; set; }
    }
    public class HospitalAssignmentRequestDto
    {
        public int LeadId { get; set; }
        public int HospitalId { get; set; }
        public int AssignedBy { get; set; }
        public string? Remarks { get; set; }
        public int AssignmentId { get; set; }
        public string? Status { get; set; }
        public string? ResponseNotes { get; set; }
        public decimal? EstimatedAmount { get; set; }
    }
    public class ProcedureRequestDto
    {
        public int ProcedureId { get; set; }
        public string? ProcedureName { get; set; }
        public string? Slug { get; set; }
        public string? Speciality { get; set; }
        public string? Category { get; set; }
        public string? Description { get; set; }
        public string? Aliases { get; set; }
        public string? Complexity { get; set; }
        public string? RecoveryCategory { get; set; }
        public string? RecoveryTime { get; set; }
        public bool InternationalPatientEligible { get; set; }
        public string? SeoTitle { get; set; }
        public string? SeoDescription { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }
    public class HospitalProcedureMappingRequestDto
    {
        public int MappingId { get; set; }
        public int HospitalId { get; set; }
        public int ProcedureId { get; set; }
        public int CreatedBy { get; set; }
    }
    public class ProcedureInclusionRequestDto
    {
        public int InclusionId { get; set; }
        public int ProcedureId { get; set; }
        public string? InclusionName { get; set; }
        public string? InclusionDescription { get; set; }
    }
    public class ProcedureExclusionRequestDto
    {
        public int ExclusionId { get; set; }
        public int ProcedureId { get; set; }
        public string? ExclusionName { get; set; }
        public string? ExclusionDescription { get; set; }
    }
    public class ProcedureFaqRequestDto
    {
        public int FaqId { get; set; }
        public int ProcedureId { get; set; }
        public string? Question { get; set; }
        public string? Answer { get; set; }
    }
    public class NotificationRequestDto
    {
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string ModuleName { get; set; }
        public int ReferenceId { get; set; }
    }
    public class PackageModerationRequestDto
    {
        public int PackageId { get; set; }
        public string Status { get; set; }
        public string? Remarks { get; set; }
        public int ReviewedBy { get; set; }
        public int HospitalUserId { get; set; }
    }
    public class HospitalCreateRequestDto
    {
        public int ClientId { get; set; } 
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public string? PostalCode { get; set; }
        public string? ProfileName { get; set; }
        public string? ProfileLogo { get; set; }
        public string? ProfileBio { get; set; }
        public string? ProfilePhone { get; set; }
        public string? ProfileEmail { get; set; }
        public string? MapUrl { get; set; }
        public string? WorkingHours { get; set; }
        public string? EstablishYear { get; set; }
        public string? CredentialBody { get; set; }
        public string? Ownership { get; set; }
        public int BedsNo { get; set; }
        public bool EmergencyAvailable { get; set; }
        public bool AmbulanceService { get; set; }
        public string? SpecializedDepartment { get; set; }
        public int DoctorsNo { get; set; }
        public string? EducationalQualification { get; set; }
        public string? InsuranceAccepted { get; set; }
        public string? Phone1 { get; set; }
        public string? Phone2 { get; set; }
        public string? MedicalSystem { get; set; }
        public string? Care { get; set; }
        public string? Accommodation { get; set; }
        public string? InternationalPatientService { get; set; }
        public int CreatedBy { get; set; }
    }


}