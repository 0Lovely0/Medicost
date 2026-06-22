namespace MedicostReact.Server.DTOs.Response
{
    public class HospitalResponse
    {
        #region Dashboard

        public class DashboardDto
        {
            public int TotalAssignedLeads { get; set; }
            public int TotalAssignedProcedures { get; set; }
            public int PendingLeads { get; set; }
            public int AcceptedLeads { get; set; }
            public List<RecentLeadDto> RecentLeads { get; set; } = [];
        }

        public class RecentLeadDto
        {
            public int LeadId { get; set; }
            public string? Status { get; set; }
            public DateTime AssignedAt { get; set; }
            public string? Remarks { get; set; }
        }

        #endregion

        #region Leads

        public class AssignedLeadDto
        {
            public int AssignmentId { get; set; }
            public int LeadId { get; set; }
            public int HospitalId { get; set; }
            public int AssignedBy { get; set; }
            public DateTime AssignedAt { get; set; }
            public string? Status { get; set; }
            public int InquiryId { get; set; }
            public string? Remarks { get; set; }
            public int? EstimateId { get; set; }
            public decimal? MinPrice { get; set; }
            public decimal? MaxPrice { get; set; }
            public string? Currency { get; set; }
        }

        public class HospitalLeadRespondRequestDto
        {
            public int AssignmentId { get; set; }
            public string? ResponseNotes { get; set; }
            public decimal? EstimatedAmount { get; set; }
            public string? Status { get; set; }
        }

        #endregion

        #region Procedures

        public class AssignedProcedureDto
        {
            public int ProcedureId { get; set; }
            public string? ProcedureName { get; set; }
            public string? Speciality { get; set; }
            public string? Category { get; set; }
            public string? Complexity { get; set; }
            public string? RecoveryTime { get; set; }
        }

        #endregion

        #region Package Pricing

        public class HospitalPackageResponseDto
        {
            public int PackageId { get; set; }
            public int HospitalId { get; set; }
            public int ProcedureId { get; set; }
            public string? ProcedureName { get; set; }
            public decimal BasePrice { get; set; }
            public decimal MinPrice { get; set; }
            public decimal MaxPrice { get; set; }
            public string Currency { get; set; } = "INR";
            public string? RoomCategory { get; set; }
            public int StayDays { get; set; }
            public bool IcuIncluded { get; set; }
            public int? IcuDays { get; set; }
            public bool ImplantIncluded { get; set; }
            public string? ImplantCategory { get; set; }
            public bool RoboticIncluded { get; set; }
            public DateTime? ValidUntil { get; set; }
            public string? AvailabilityStatus { get; set; }
            public string? ModerationStatus { get; set; }
            public string? InternalNotes { get; set; }
            public DateTime? CreatedAt { get; set; }
            public DateTime? UpdatedAt { get; set; }
        }

        #endregion

        #region Profile

        public class HospitalProfileResponseDto
        {
            public int HospitalId { get; set; }
            public string? HospitalName { get; set; }
            public string? ContactPerson { get; set; }
            public string? Email { get; set; }
            public string? Phone { get; set; }
            public string? WhatsApp { get; set; }
            public bool InternationalPatientDesk { get; set; }
            public bool AirportPickup { get; set; }
            public bool TranslatorAvailable { get; set; }
            public bool VisaAssistance { get; set; }
            public int? CityId { get; set; }
            public string? Address { get; set; }
            public string? Accreditation { get; set; }
            public string? Website { get; set; }
        }

        #endregion

        #region Notifications

        public class NotificationResponseDto
        {
            public int NotificationId { get; set; }
            public string? Title { get; set; }
            public string? Message { get; set; }
            public string? ModuleName { get; set; }
            public int? ReferenceId { get; set; }
            public bool IsRead { get; set; }
            public DateTime? CreatedAt { get; set; }
        }

        #endregion
    }
}