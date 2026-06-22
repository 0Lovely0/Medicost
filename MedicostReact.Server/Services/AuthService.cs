using MedicostReact.Server.DTOs.Request;
using MedicostReact.Server.DTOs.Response;
using MedicostReact.Server.Helpers;
using MedicostReact.Server.Repositories;
using System.Security.Cryptography;

namespace MedicostReact.Server.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly PasswordHelper _passwordHelper;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IAuthRepository authRepository,
            PasswordHelper passwordHelper,
            ILogger<AuthService> logger)
        {
            _authRepository = authRepository;
            _passwordHelper = passwordHelper;
            _logger = logger;
        }

        public async Task<LoginResponseDto> AdminLoginAsync(LoginRequestDto request)
        {
            // ✅ Password SP handle karega — hashing nahi
            var admin = await _authRepository.GetAdminByUsernameAsync(
                request.Username,
                request.Password,
                request.Type ?? ""
            );

            if (admin is null)
            {
                _logger.LogWarning("Failed admin login: {Username}", request.Username);
                return LoginResponseDto.Failed("Invalid username or password.");
            }

            _logger.LogInformation("Admin logged in: {Username}", request.Username);
            return LoginResponseDto.ForAdmin(
                admin.Username,
                admin.Type,
                admin.CurrentSession,
                admin.CurrentSessionId
            );
        }

        public async Task<LoginResponseDto> ClientLoginAsync(LoginRequestDto request)
        {
            var client = await _authRepository.GetClientByEmailAsync(request.Username);

            if (client is null || !_passwordHelper.VerifyPassword(request.Password, client.PasswordHash, client.Salt))
            {
                _logger.LogWarning("Failed client login: {Email}", request.Username);
                return LoginResponseDto.Failed("Invalid email or password.");
            }

            if (!client.IsActive)
                return LoginResponseDto.Failed("Your account has been deactivated.");

            if (client.IsLegacyHash)
            {
                var newSalt = _passwordHelper.GenerateSalt();
                var newHash = _passwordHelper.HashPassword(request.Password, newSalt);
                await _authRepository.UpdatePasswordHashAsync(client.Id, newHash, newSalt);
                _logger.LogInformation("Legacy hash migrated for client {Id}", client.Id);
            }

            _logger.LogInformation("Client logged in: {Email}", request.Username);
            return LoginResponseDto.ForClient(client);
        }

        public async Task<string> ForgotPasswordAsync(string email)
        {
            var exists = await _authRepository.EmailExistsAsync(email);
            if (!exists)
            {
                _logger.LogWarning("Forgot password - unknown email: {Email}", email);
                return string.Empty;
            }

            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
                .Replace("+", "-").Replace("/", "_").Replace("=", "");

            await _authRepository.SaveResetTokenAsync(email, token, DateTime.UtcNow.AddMinutes(30));
            _logger.LogInformation("Reset token generated for {Email}", email);
            return token;
        }

        public async Task<bool> ResetPasswordAsync(string token, string newPassword)
        {
            if (!await _authRepository.IsResetTokenValidAsync(token))
            {
                _logger.LogWarning("Invalid/expired reset token used.");
                return false;
            }

            var salt = _passwordHelper.GenerateSalt();
            var hash = _passwordHelper.HashPassword(newPassword, salt);
            var result = await _authRepository.ExecuteResetPasswordAsync(token, hash, salt);

            if (result) _logger.LogInformation("Password reset successful.");
            return result;
        }
    }
}