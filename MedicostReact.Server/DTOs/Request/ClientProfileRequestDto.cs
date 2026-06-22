using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MedicostReact.Server.DTOs.Request
{
    public class ClientProfileRequestDto
    {
        public int? ProfileId { get; set; }
        public string? FullName { get; set; }
        public string? Slug { get; set; }
        public string? Bio { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? MapUrl { get; set; }
        public string? WorkingHours { get; set; }
        public string? EstablishYear { get; set; }
        public IFormFile? Logo { get; set; }

        // Hospital (Role 1)
        public int? HospitalId { get; set; }
        public string? HospitalCredentialBody { get; set; }
        public string? HospitalOwnership { get; set; }
        public int? HospitalBedsNo { get; set; }
        public bool? HospitalEmergencyAvailable { get; set; }
        public bool? HospitalAmbulanceService { get; set; }
        public string? HospitalSpecializedDepartment { get; set; }
        public int? HospitalDoctorsNo { get; set; }
        public string? HospitalEducationalQualification { get; set; }
        public string? HospitalInsuranceAccepted { get; set; }
        public string? HospitalPhone1 { get; set; }
        public string? HospitalPhone2 { get; set; }
        public string? HospitalMail { get; set; }
        public string? HospitalCity { get; set; }
        public string? HospitalState { get; set; }
        public string? HospitalCountry { get; set; }
        public string? HospitalMedicalSystem { get; set; }
        public string? HospitalCare { get; set; }
        public string? HospitalAccommodation { get; set; }
        public string? HospitalInternationalPatientService { get; set; }

        // Clinical Lab (Role 2)
        public int? ClinicalLabId { get; set; }
        public string? ClinicalLabType { get; set; }
        public string? ClinicalAccreditationBodies { get; set; }
        public string? ClinicalLabOwnership { get; set; }
        public bool? ClinicalSampleService { get; set; }
        public string? ClinicalStaffCount { get; set; }
        public bool? ClinicalSpecializedDepartment { get; set; }

        // Diagnostic Center (Role 3)
        public int? DiagnosticId { get; set; }
        public string? DiagnosticType { get; set; }
        public bool? DiagnosticImagingAvailable { get; set; }
        public string? DiagnosticMachineDetails { get; set; }
        public bool? DiagnosticEmergencyScan { get; set; }
        public string? DiagnosticOwnership { get; set; }

        // Doctor/Clinic (Role 4)
        public int? DoctorId { get; set; }
        public string? DoctorName { get; set; }
        public string? DoctorQualification { get; set; }
        public string? DoctorSpecialization { get; set; }
        public string? DoctorExperience { get; set; }
        public string? DoctorMedicalRegNo { get; set; }
        public string? DoctorFee { get; set; }
        public bool? DoctorOnlineAppointment { get; set; }
        public string? DoctorLanguage { get; set; }
    }

    public class ClientDocumentUploadRequestDto
    {
        [FromForm(Name = "DocumentNames")]
        public List<string> DocumentNames { get; set; } = new();

        [FromForm(Name = "Documents")]
        public List<IFormFile> Documents { get; set; } = new();
    }
    public class ClientMedicalServiceRequestDto
    {
        [FromForm(Name = "service_id")]
        public int? ServiceId { get; set; }

        [FromForm(Name = "client_service_cat")]
        public string? ServiceCategory { get; set; }

        [FromForm(Name = "client_service")]
        public string? Service { get; set; }

        [FromForm(Name = "client_service_title")]
        public string? ServiceTitle { get; set; }

        [FromForm(Name = "client_service_des")]
        public string? ServiceDescription { get; set; }

        [FromForm(Name = "client_service_date")]
        public string? ServiceDate { get; set; }

        [FromForm(Name = "client_service_image")]
        public IFormFile? ServiceImage { get; set; }
    }


}