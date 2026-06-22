using MedicostReact.Server.Repositories;

namespace MedicostReact.Server.DTOs.Response
{
    public class LoginResponseDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Username { get; set; }
        public string? Type { get; set; }
        public string? CurrentSession { get; set; }
        public string? CurrentSessionId { get; set; }
        public int? ClientId { get; set; }
        public string? ClientRole { get; set; }
        public string? ClientEmail { get; set; }
        public bool? IsFranchise { get; set; }
        public bool? IsVerified { get; set; }
        public int? HospitalId { get; set; }

        public static LoginResponseDto Failed(string message)
            => new() { IsSuccess = false, Message = message };

        public static LoginResponseDto ForAdmin(
            string username, string type,
            string session, string sessionId)
            => new()
            {
                IsSuccess = true,
                Username = username,
                Type = type,
                CurrentSession = session,
                CurrentSessionId = sessionId
            };

        public static LoginResponseDto ForClient(ClientLoginData client)
            => new()
            {
                IsSuccess = true,
                ClientId = client.Id,
                ClientEmail = client.Email,
                ClientRole = client.Role,
                IsFranchise = client.IsFranchise,
                IsVerified = client.IsVerified,
                HospitalId = client.HospitalId
            };
    }
}