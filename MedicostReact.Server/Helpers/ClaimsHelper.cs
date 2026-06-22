using System.Security.Claims;

namespace MedicostReact.Server.Helpers
{
    public static class ClaimsHelper
    {
        public const string HospitalIdClaim = "hospital_id";
        public const string ClientIdClaim = "client_id";
        public const string ClientRoleClaim = "client_role";
        public const string ClientEmailClaim = "client_email";

        public static int? GetHospitalId(ClaimsPrincipal user)
        {
            var claim = user.FindFirst(HospitalIdClaim)?.Value;
            return int.TryParse(claim, out var id) ? id : null;
        }

        public static int GetHospitalIdOrThrow(ClaimsPrincipal user)
        {
            return GetHospitalId(user)
                ?? throw new UnauthorizedAccessException("hospital_id claim missing.");
        }

        public static int? GetClientId(ClaimsPrincipal user)
        {
            var claim = user.FindFirst(ClientIdClaim)?.Value;
            return int.TryParse(claim, out var id) ? id : null;
        }

        public static int GetClientIdOrThrow(ClaimsPrincipal user)
        {
            return GetClientId(user)
                ?? throw new UnauthorizedAccessException("client_id claim missing.");
        }

        public static string? GetClientRole(ClaimsPrincipal user)
            => user.FindFirst(ClientRoleClaim)?.Value;

        public static string? GetEmail(ClaimsPrincipal user)
            => user.FindFirst(ClientEmailClaim)?.Value;
    }
}