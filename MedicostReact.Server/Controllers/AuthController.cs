using MedicostReact.Server.DTOs.Request;
using MedicostReact.Server.Helpers;
using MedicostReact.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace MedicostReact.Server.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly JwtHelper _jwtHelper;

        public AuthController(IAuthService authService, JwtHelper jwtHelper)
        {
            _authService = authService;
            _jwtHelper = jwtHelper;
        }

        #region Admin Login

        [HttpPost("admin-login")]
        public async Task<IActionResult> AdminLogin([FromBody] LoginRequestDto request)
        {
            var result = await _authService.AdminLoginAsync(request);

            if (!result.IsSuccess)
                return Unauthorized(new { success = false, message = result.Message });

            var token = _jwtHelper.GenerateAdminToken(
                result.Username,
                result.Type
            );

            return Ok(new { success = true, token, data = result });
        }

        #endregion

        #region Client Login

        [HttpPost("client-login")]
        public async Task<IActionResult> ClientLogin([FromBody] LoginRequestDto request)
        {
            var result = await _authService.ClientLoginAsync(request);

            // ✅ Early return — failure pe
            if (!result.IsSuccess)
                return Unauthorized(new { success = false, message = result.Message });

            // ✅ ClientId int hona chahiye — AuthService fix karo
            var token = _jwtHelper.GenerateClientToken(
               result.ClientId ?? 0,  // int? → int
               result.ClientEmail ?? string.Empty,
               result.ClientRole ?? string.Empty,
               result.HospitalId
           );

            return Ok(new { success = true, token, data = result });
        }

        #endregion

        #region Password Reset

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto request)
        {
            // ✅ [ApiController] automatic validation karta hai agar DTO mein [Required] ho
            await _authService.ForgotPasswordAsync(request.Email);

            // ✅ Token client ko mat bhejo — sirf email mein jaana chahiye
            return Ok(new
            {
                success = true,
                message = "Password reset link aapki email pe bhej diya gaya hai."
            });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto request)
        {
            // ✅ Result check karo
            var result = await _authService.ResetPasswordAsync(request.Token, request.NewPassword);

            if (!result)
                return BadRequest(new { success = false, message = "Invalid or expired token." });

            return Ok(new { success = true, message = "Password successfully reset." });
        }

        #endregion
    }
}