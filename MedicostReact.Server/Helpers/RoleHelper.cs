using MedicostReact.Server.Constants;

namespace MedicostReact.Server.Helpers
{
    public static class RoleHelper
    {
        public static string GetRoleName(string? roleId) => roleId switch
        {
            "1" => Roles.Patient,
            "2" => Roles.HospitalAdmin,
            "3" => Roles.MedicalReviewer,
            "4" => Roles.MedicostAdmin,
            _ => Roles.Patient
        };

        public static string GetRoleName(int roleId)
            => GetRoleName(roleId.ToString());
    }
}