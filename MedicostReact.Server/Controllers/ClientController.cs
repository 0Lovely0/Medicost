using MedicostReact.Server.DTOs.Request;
using MedicostReact.Server.Helpers;
using MedicostReact.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedicostReact.Server.Controllers
{
    [Route("api/client")]
    [ApiController]
    [Authorize]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientController(IClientService clientService)
        {
            _clientService = clientService;
        }

        private (int clientId, string email, int hospitalId) ExtractClaims()
        {
            var clientId = ClaimsHelper.GetClientIdOrThrow(User);
            var email = ClaimsHelper.GetEmail(User) ?? "";
            var hospitalId = ClaimsHelper.GetHospitalId(User) ?? 0;

            return (clientId, email, hospitalId);
        }

        #region Client Profile

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var (clientId, _, hospitalId) = ExtractClaims();
            var result = await _clientService.GetProfileAsync(clientId, hospitalId);
            return Ok(result);
        }

        [HttpPost("createprofile")]
        public async Task<IActionResult> CreateProfile([FromForm] ClientProfileRequestDto request)
        {
            var (clientId, _, hospitalId) = ExtractClaims();
            var result = await _clientService.CreateProfileAsync(clientId, hospitalId, request);
            return Ok(result);
        }

        [HttpPut("updateprofile")]
        public async Task<IActionResult> UpdateProfile([FromForm] ClientProfileRequestDto request)
        {
            var (clientId, _, hospitalId) = ExtractClaims();
            var result = await _clientService.UpdateProfileAsync(clientId, hospitalId, request);
            return Ok(result);
        }

        [HttpDelete("deleteprofile")]
        public async Task<IActionResult> DeleteProfile()
        {
            var (clientId, _, hospitalId) = ExtractClaims();
            var result = await _clientService.DeleteProfileAsync(clientId, hospitalId);
            return Ok(result);
        }

        #endregion

        #region Client Documents

        [HttpGet("documents")]
        public async Task<IActionResult> GetDocuments()
        {
            var (clientId, _, _) = ExtractClaims();
            var result = await _clientService.GetDocumentsAsync(clientId);
            return Ok(result);
        }

        [HttpPost("uploaddocuments")]
        public async Task<IActionResult> UploadDocuments([FromForm] ClientDocumentUploadRequestDto request)
        {
            var (clientId, _, _) = ExtractClaims();
            var result = await _clientService.UploadDocumentsAsync(clientId, request);
            return Ok(result);
        }

        [HttpDelete("deletedocuments/{documentId}")]
        public async Task<IActionResult> DeleteDocument(int documentId)
        {
            var (clientId, _, _) = ExtractClaims();
            var result = await _clientService.DeleteDocumentAsync(clientId, documentId);
            return Ok(result);
        }

        #endregion

        #region Hospital Search

        [AllowAnonymous]
        [HttpGet("hospitallist")]
        public async Task<IActionResult> GetHospitals(string? country, int? serviceId)
        {
            var result = await _clientService.GetHospitalsAsync(country, serviceId, null);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetHospital(int id)
        {
            var result = await _clientService.GetHospitalsAsync(null, null, id);
            return Ok(result);
        }

        #endregion

        #region Client Services

        [AllowAnonymous]
        [HttpGet("services")]
        public async Task<IActionResult> GetServices()
        {
            var result = await _clientService.GetServicesAsync();
            return Ok(result);
        }

        [HttpPost("services")]
        public async Task<IActionResult> CreateService([FromForm] ClientMedicalServiceRequestDto request)
        {
            var (clientId, _, _) = ExtractClaims();
            var result = await _clientService.CreateServiceAsync(clientId, request);
            return Ok(result);
        }

        [HttpPut("updateservices")]
        public async Task<IActionResult> UpdateService([FromForm] ClientMedicalServiceRequestDto request)
        {
            var (clientId, _, _) = ExtractClaims();
            var result = await _clientService.UpdateServiceAsync(clientId, request);
            return Ok(result);
        }

        [HttpDelete("deleteservices/{serviceId}")]
        public async Task<IActionResult> DeleteService(int serviceId)
        {
            var result = await _clientService.DeleteServiceAsync(serviceId);
            return Ok(result);
        }

        #endregion

        #region Client Packages

        [HttpGet("clientpackages")]
        public async Task<IActionResult> GetPackages(int? packageId, int? serviceId)
        {
            var (clientId, _, _) = ExtractClaims();
            var result = await _clientService.GetPackagesAsync(clientId, packageId, serviceId);
            return Ok(result);
        }

        [HttpGet("clientpackages/{packageId}")]
        public async Task<IActionResult> GetPackage(int packageId)
        {
            var (clientId, _, _) = ExtractClaims();
            var result = await _clientService.GetPackagesAsync(clientId, packageId, null);
            return Ok(result);
        }

        #endregion
    }
}