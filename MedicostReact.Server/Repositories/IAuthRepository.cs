using MedicostReact.Server.DTOs.Request;
using MedicostReact.Server.DTOs.Response;

namespace MedicostReact.Server.Repositories
{
    public interface IAuthRepository
    {
        // ✅ Existing
        Task<bool> EmailExistsAsync(string email);
        Task SaveResetTokenAsync(string email, string token, DateTime expiresAt);
        Task<bool> ExecuteResetPasswordAsync(string token, string passwordHash, string salt);

        // ✅ Naye
        Task<AdminLoginData?> GetAdminByUsernameAsync(string username, string password, string type);
        Task<ClientLoginData?> GetClientByEmailAsync(string email);
        Task<bool> IsResetTokenValidAsync(string token);
        Task UpdatePasswordHashAsync(int clientId, string hash, string salt);
    }

    // ✅ Repository return models — DTO nahi
    public class AdminLoginData
    {
        public string Username { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;
        public string CurrentSession { get; set; } = string.Empty;
        public string CurrentSessionId { get; set; } = string.Empty;
    }

    public class ClientLoginData
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsFranchise { get; set; }
        public bool IsVerified { get; set; }
        public bool IsLegacyHash { get; set; }
        public int? HospitalId { get; set; }
    }
}