namespace MedicostReact.Server.DTOs.Request
{
    public class HospitalRequest
    {
        #region Lead

        public class HospitalLeadResponseRequestDto
        {
            public int AssignmentId { get; set; }
            public string? ResponseNotes { get; set; }
            public decimal? EstimatedAmount { get; set; }
            public string? Status { get; set; }
        }

        #endregion

        #region Package Pricing

        public class HospitalPackagePricingRequestDto
        {
            public int HospitalId { get; set; }
            public int PackageId { get; set; }
            public int ProcedureId { get; set; }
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
            public string? InternalNotes { get; set; }
        }

        #endregion

        #region Profile

        public class HospitalProfileUpdateRequestDto
        {
            public int HospitalId { get; set; }
            public string? ContactPerson { get; set; }
            public string? Email { get; set; }
            public string? Phone { get; set; }
            public string? WhatsApp { get; set; }
            public bool? InternationalPatientDesk { get; set; }
            public bool? AirportPickup { get; set; }
            public bool? TranslatorAvailable { get; set; }
            public bool? VisaAssistance { get; set; }
        }

        #endregion
    }
}