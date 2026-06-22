namespace MedicostReact.Server.Constants
{
    public static class Roles
    {
        public const string MedicostAdmin = "MedicostAdmin";
        public const string HospitalAdmin = "HospitalAdmin";
        public const string MedicalReviewer = "MedicalReviewer";
        public const string Patient = "Patient";

        public const string AdminAndHospital = HospitalAdmin + "," + MedicostAdmin;
        public const string HospitalStaff = HospitalAdmin + "," + MedicalReviewer;
        public const string AllHospitalRoles = HospitalAdmin + "," + MedicalReviewer + "," + Patient;
    }
}