namespace MedicostReact.Server.DTOs.Response
{
    public class RoleResponseDto
    {
        public string? RoleId { get; set; }
        public string? RoleName { get; set; }
        public string? RoleStatus { get; set; }
    }
    public class PageResponseDto
    {
        public int PageId { get; set; }
        public string PageName { get; set; } = string.Empty;
        public string PageLink { get; set; } = string.Empty;
        public string PageIcon { get; set; } = string.Empty;
        public string PageType { get; set; } = string.Empty;
    }
    public class ClientResponseDto
    {
        public string? ClientId { get; set; }
        public string? ClientRole { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public string? IsFranchise { get; set; }
        public string? PostalCode { get; set; }
        public string? IsVerified { get; set; }
    }

    public class ServiceCategoryResponseDto
    {
        public string? ServiceCategoryId { get; set; }
        public string? ServiceCategoryName { get; set; }
        public string? ServiceCategoryRole { get; set; }
        public string? Description { get; set; }
        public string? UserRoleId { get; set; }
        public string? UserRoleName { get; set; }
        public bool Status { get; set; }
    }

    public class ServiceResponseDto
    {
        public string? ServiceId { get; set; }
        public string? ServiceName { get; set; }
        public string? ServiceCategoryId { get; set; }
        public string? ServiceCategoryName { get; set; }
        public string? Description { get; set; }
        public bool Status { get; set; }
    }

    public class ClientServiceResponseDto
    {
        public int ClientServiceId { get; set; }
        public int ClientRegistrationId { get; set; }
        public string? ServiceCategoryId { get; set; }
        public string? ServiceId { get; set; }
        public string? ServiceTitle { get; set; }
        public string? Description { get; set; }
        public bool Status { get; set; }
    }

    public class PackageResponseDto
    {
        public string? PackageId { get; set; }
        public string? ClientServiceId { get; set; }
        public string? PackageName { get; set; }
        public string? Description { get; set; }
        public decimal BasePrice { get; set; }
        public string? BaseCurrency { get; set; }
        public string? Duration { get; set; }
        public string? Status { get; set; }
    }

    public class InquiryResponseDto
    {
        public int InquiryId { get; set; }
        public int ClientId { get; set; }
        public int? ServiceId { get; set; }
        public int? PackageId { get; set; }
        public string? Subject { get; set; }
        public string? Message { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class LeadResponseDto
    {
        public int LeadId { get; set; }
        public int InquiryId { get; set; }
        public int? HospitalId { get; set; }
        public string? HospitalName { get; set; }
        public string? InquirySubject { get; set; }
        public string? Remarks { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class EstimateResponseDto
    {
        public int EstimateId { get; set; }
        public int LeadId { get; set; }
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
        public string? Currency { get; set; }
        public string? Remarks { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class CommissionResponseDto
    {
        public int CommissionId { get; set; }
        public int LeadId { get; set; }
        public int EstimateId { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal CommissionPercentage { get; set; }
        public string? Remarks { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class DashboardResponseDto
    {
        public int TotalClients { get; set; }
        public int TotalServices { get; set; }
        public int TotalPackages { get; set; }
        public int TotalInquiries { get; set; }
        public int TotalLeads { get; set; }
        public int TotalEstimates { get; set; }
        public int TodayInquiries { get; set; }
        public int TodayLeads { get; set; }
        public int TodayEstimates { get; set; }
        public int MonthlyInquiries { get; set; }
        public int MonthlyLeads { get; set; }
        public int MonthlyEstimates { get; set; }
    }
    public class LeadNoteResponseDto
    {
        public int NoteId { get; set; }
        public int LeadId { get; set; }
        public string? NoteText { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class MedicalDocumentResponseDto
    {
        public int DocumentId { get; set; }
        public int InquiryId { get; set; }
        public string? FileName { get; set; }
        public string? FileUrl { get; set; }
        public string? FileType { get; set; }
        public string? AccessLevel { get; set; }
        public string? ReviewStatus { get; set; }
        public string? ReviewNotes { get; set; }
        public int? ReviewedBy { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public DateTime UploadedAt { get; set; }
    }
    public class HospitalAssignmentResponseDto
    {
        public int AssignmentId { get; set; }
        public int LeadId { get; set; }
        public int HospitalId { get; set; }
        public int AssignedBy { get; set; }
        public DateTime AssignedAt { get; set; }
        public string? Status { get; set; }
        public string? Remarks { get; set; }
        public string? ResponseNotes { get; set; }
        public decimal? EstimatedAmount { get; set; }
    }
    public class ProcedureResponseDto
    {
        public int ProcedureId { get; set; }
        public string? ProcedureName { get; set; }
        public string? Slug { get; set; }
        public string? Speciality { get; set; }
        public string? Category { get; set; }
        public string? Description { get; set; }
        public string? Complexity { get; set; }
        public string? RecoveryCategory { get; set; }
        public string? SeoTitle { get; set; }
        public string? SeoDescription { get; set; }
        public string? RecoveryTime { get; set; }
        public bool InternationalPatientEligible { get; set; }
    }
    public class HospitalProcedureMappingResponseDto
    {
        public int MappingId { get; set; }
        public int HospitalId { get; set; }
        public int ProcedureId { get; set; }
        public string? HospitalName { get; set; }
        public string? ProcedureName { get; set; }
    }
    public class ProcedureInclusionResponseDto
    {
        public int InclusionId { get; set; }
        public int ProcedureId { get; set; }
        public string? InclusionName { get; set; }
        public string? InclusionDescription { get; set; }
    }
    public class ProcedureExclusionResponseDto
    {
        public int ExclusionId { get; set; }
        public int ProcedureId { get; set; }
        public string? ExclusionName { get; set; }
        public string? ExclusionDescription { get; set; }
    }
    public class ProcedureFaqResponseDto
    {
        public int FaqId { get; set; }
        public int ProcedureId { get; set; }
        public string? Question { get; set; }
        public string? Answer { get; set; }
    }
    public class NotificationResponseDto
    {
        public int NotificationId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string ModuleName { get; set; }
        public int ReferenceId { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }
    public class PackageModerationResponseDto
    {
        public int ModerationId { get; set; }
        public int PackageId { get; set; }
        public int HospitalUserId { get; set; }
        public string PackageName { get; set; }
        public string Status { get; set; }
        public string? Remarks { get; set; }
        public int? ReviewedBy { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class HospitalAdminResponseDto
    {
        // IDs
        public int HospitalId { get; set; }      // h_id
        public int ProfileId { get; set; }        // c_profile_id
        public int ClientId { get; set; }         // client_id

        // Registration info
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public bool IsVerified { get; set; }
        public string? Status { get; set; }

        // Profile info
        public string? ProfileName { get; set; }
        public string? ProfileLogo { get; set; }
        public string? ProfileBio { get; set; }
        public string? ProfilePhone { get; set; }
        public string? ProfileEmail { get; set; }
        public string? MapUrl { get; set; }
        public string? WorkingHours { get; set; }
        public string? EstablishYear { get; set; }

        // Hospital specific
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
        public DateTime CreatedAt { get; set; }

        // Performance
        public int TotalPackages { get; set; }
        public int ApprovedPackages { get; set; }
        public int TotalLeadsAssigned { get; set; }
        public int LeadsResponded { get; set; }
    }
    public class HospitalPerformanceDto
    {
        public int HospitalId { get; set; }
        public int TotalPackages { get; set; }
        public int ApprovedPackages { get; set; }
        public int TotalLeadsAssigned { get; set; }
        public int LeadsResponded { get; set; }
    }
}


