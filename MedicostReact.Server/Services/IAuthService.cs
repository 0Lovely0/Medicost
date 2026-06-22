using MedicostReact.Server.DTOs.Request;
using MedicostReact.Server.DTOs.Response;

namespace MedicostReact.Server.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDto> AdminLoginAsync(LoginRequestDto request);
        Task<LoginResponseDto> ClientLoginAsync(LoginRequestDto request);
        Task<string> ForgotPasswordAsync(string email);
        Task<bool> ResetPasswordAsync(string token, string newPassword);
    }
}