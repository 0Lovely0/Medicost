using MedicostReact.Server.Helpers;
using MedicostReact.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static MedicostReact.Server.DTOs.Request.HospitalRequest;
using static MedicostReact.Server.DTOs.Response.HospitalResponse;

namespace MedicostReact.Server.Controllers
{
    [ApiController]
    [Route("api/hospital")]
    [Authorize]
    public class HospitalController : ControllerBase
    {
        private readonly IHospitalService _hospitalService;
        private readonly ILogger<HospitalController> _logger;

        public HospitalController(
            IHospitalService hospitalService,
            ILogger<HospitalController> logger)
        {
            _hospitalService = hospitalService;
            _logger = logger;
        }
        private int GetHospitalIdOrFail() => ClaimsHelper.GetHospitalIdOrThrow(User);

        #region Dashboard

        [HttpGet("clientdashboard")]
        public async Task<IActionResult> Dashboard()
        {
            var hospitalId = GetHospitalIdOrFail();
            var result = await _hospitalService.GetDashboardAsync(hospitalId);
            return Ok(new { success = true, data = result });
        }

        #endregion

        #region Procedures

        [HttpGet("assigned-procedures")]
        public async Task<IActionResult> GetAssignedProcedures()
        {
            var hospitalId = GetHospitalIdOrFail();
            var result = await _hospitalService.GetAssignedProceduresAsync(hospitalId);
            return Ok(new { success = true, data = result });
        }

        #endregion

        #region Leads

        [HttpGet("assigned-leads")]
        public async Task<IActionResult> AssignedLeads()
        {
            var hospitalId = GetHospitalIdOrFail();
            var result = await _hospitalService.GetAssignedLeadsAsync(hospitalId);
            return Ok(new { success = true, data = result });
        }

        [HttpPut("lead/{assignmentId}/respond")]
        public async Task<IActionResult> RespondToLead(
            int assignmentId,
            [FromBody] HospitalLeadRespondRequestDto request)
        {
            var hospitalId = GetHospitalIdOrFail();
            request.AssignmentId = assignmentId;

            var result = await _hospitalService.RespondToLeadAsync(hospitalId, request);
            if (!result)
                return BadRequest(new { success = false, message = "Failed to respond. Assignment not found." });

            return Ok(new { success = true, message = "Response submitted successfully." });
        }

        #endregion

        #region Hospital Package Pricing

        [HttpPost("package/submit")]
        public async Task<IActionResult> SubmitPackagePrice([FromBody] HospitalPackagePricingRequestDto request)
        {
            var hospitalId = GetHospitalIdOrFail();
            request.HospitalId = hospitalId;

            var result = await _hospitalService.SubmitPackagePriceAsync(request);
            if (!result)
                return BadRequest(new { success = false, message = "Failed to submit package price." });

            return Ok(new { success = true, message = "Package price submitted for review." });
        }

        [HttpPut("package/update/{packageId}")]
        public async Task<IActionResult> UpdatePackagePrice(
            int packageId,
            [FromBody] HospitalPackagePricingRequestDto request)
        {
            var hospitalId = GetHospitalIdOrFail();
            request.HospitalId = hospitalId;
            request.PackageId = packageId;

            var result = await _hospitalService.UpdatePackagePriceAsync(request);
            if (!result)
                return BadRequest(new { success = false, message = "Failed to update. Package not found or not editable." });

            return Ok(new { success = true, message = "Package updated successfully." });
        }

        [HttpGet("package/list")]
        public async Task<IActionResult> GetMyPackages()
        {
            var hospitalId = GetHospitalIdOrFail();
            var result = await _hospitalService.GetMyPackagesAsync(hospitalId);
            return Ok(new { success = true, data = result });
        }

        [HttpGet("package/{packageId}")]
        public async Task<IActionResult> GetPackageById(int packageId)
        {
            var hospitalId = GetHospitalIdOrFail();
            var result = await _hospitalService.GetPackageByIdAsync(hospitalId, packageId);

            if (result == null)
                return NotFound(new { success = false, message = "Package not found." });

            return Ok(new { success = true, data = result });
        }

        [HttpPut("package/{packageId}/resubmit")]
        public async Task<IActionResult> ResubmitPackage(int packageId)
        {
            var hospitalId = GetHospitalIdOrFail();
            var result = await _hospitalService.ResubmitPackageAsync(hospitalId, packageId);

            if (!result)
                return BadRequest(new { success = false, message = "Cannot resubmit. Package not in NeedsRevision status." });

            return Ok(new { success = true, message = "Package resubmitted for review." });
        }

        #endregion

        #region Hospital Profile

        [HttpGet("hospitalprofile")]
        public async Task<IActionResult> GetProfile()
        {
            var hospitalId = GetHospitalIdOrFail();
            var result = await _hospitalService.GetProfileAsync(hospitalId);

            if (result == null)
                return NotFound(new { success = false, message = "Profile not found." });

            return Ok(new { success = true, data = result });
        }

        // ✅ NEW
        [HttpPut("hospitalprofile")]
        public async Task<IActionResult> UpdateProfile([FromForm] HospitalProfileUpdateRequestDto request)
        {
            var hospitalId = GetHospitalIdOrFail();
            request.HospitalId = hospitalId; // ensure hospital can only update its own profile

            var result = await _hospitalService.UpdateProfileAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to update hospital profile." });

            return Ok(new { success = true, message = "Hospital profile updated successfully." });
        }

        #endregion

        #region Notifications

        [HttpGet("notification/list")]
        public async Task<IActionResult> GetNotifications()
        {
            var hospitalId = GetHospitalIdOrFail();
            var result = await _hospitalService.GetNotificationsAsync(hospitalId);
            return Ok(new { success = true, data = result });
        }

        [HttpPut("notification/read/{notificationId}")]
        public async Task<IActionResult> MarkNotificationRead(int notificationId)
        {
            var hospitalId = GetHospitalIdOrFail();
            var result = await _hospitalService.MarkNotificationReadAsync(hospitalId, notificationId);

            if (!result)
                return BadRequest(new { success = false, message = "Notification not found." });

            return Ok(new { success = true, message = "Notification marked as read." });
        }

        #endregion
    }
}