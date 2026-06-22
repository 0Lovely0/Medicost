using MedicostReact.Server.DTOs.Request;
using MedicostReact.Server.DTOs.Response;
using MedicostReact.Server.Exceptions;
using MedicostReact.Server.Helpers;
using MedicostReact.Server.Repositories;

namespace MedicostReact.Server.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepository;
        private readonly FileUploadHelper _fileUploadHelper;
        private readonly ILogger<ClientService> _logger;

        private static readonly string[] AllowedDocExtensions = { ".pdf", ".jpg", ".jpeg", ".png" };
        private const long MaxDocSize = 5 * 1024 * 1024; // 5MB

        public ClientService(
            IClientRepository clientRepository,
            FileUploadHelper fileUploadHelper,
            ILogger<ClientService> logger)
        {
            _clientRepository = clientRepository;
            _fileUploadHelper = fileUploadHelper;
            _logger = logger;
        }

        #region Client Profile

        public async Task<ApiResponseDto> GetProfileAsync(int clientId, int hospitalId)
        {
            var data = await _clientRepository.GetProfileAsync(clientId, hospitalId);
            return ApiResponseDto.Ok("Profile fetched successfully.", data);
        }

        public async Task<ApiResponseDto> CreateProfileAsync(int clientId, int hospitalId, ClientProfileRequestDto request)
        {
            var profileExists = await _clientRepository.ProfileExistsAsync(clientId);
            if (profileExists)
                throw new ConflictException("Profile already exists.");

            // ✅ Slug auto-generate
            request.Slug = GenerateSlug(request.FullName, clientId);
            request.MapUrl = MapHelper.ConvertToEmbedMapUrl(request.MapUrl);

            string? logoPath = null;
            if (request.Logo != null)
                logoPath = await _fileUploadHelper.SaveFileAsync(request.Logo, "uploads/client-profile");

            var result = await _clientRepository.CreateProfileAsync(clientId, hospitalId, request, logoPath);
            if (!result) throw new AppValidationException("Failed to create profile.");

            _logger.LogInformation("Profile created for client {ClientId}", clientId);
            var profile = await _clientRepository.GetProfileAsync(clientId, hospitalId);
            return ApiResponseDto.Ok("Profile created successfully.", profile);
        }

        public async Task<ApiResponseDto> UpdateProfileAsync(int clientId, int hospitalId, ClientProfileRequestDto request)
        {
            string? logoPath = null;
            if (request.Logo != null)
                logoPath = await _fileUploadHelper.SaveFileAsync(request.Logo, "uploads/client-profile");

            // ✅ Slug handle
            if (string.IsNullOrWhiteSpace(request.Slug))
            {
                var existingSlug = await _clientRepository.GetSlugByProfileIdAsync(request.ProfileId!.Value);
                request.Slug = !string.IsNullOrWhiteSpace(existingSlug)
                    ? existingSlug
                    : GenerateSlug(request.FullName, clientId);
            }
            request.MapUrl = MapHelper.ConvertToEmbedMapUrl(request.MapUrl);

            var result = await _clientRepository.UpdateProfileAsync(clientId, hospitalId, request, logoPath);
            if (!result) throw new AppValidationException("Failed to update profile.");

            _logger.LogInformation("Profile updated for client {ClientId}", clientId);
            var profile = await _clientRepository.GetProfileAsync(clientId, hospitalId);
            return ApiResponseDto.Ok("Profile created successfully.", profile);
        }

        public async Task<ApiResponseDto> DeleteProfileAsync(int clientId, int hospitalId)
        {
            var result = await _clientRepository.DeleteProfileAsync(clientId, hospitalId);
            if (!result) throw new NotFoundException("Profile not found.");

            _logger.LogInformation("Profile deleted for client {ClientId}", clientId);
            return ApiResponseDto.Ok("Profile deleted successfully.");
        }

        #endregion

        #region Client Documents

        public async Task<ApiResponseDto> GetDocumentsAsync(int clientId)
        {
            var data = await _clientRepository.GetDocumentsAsync(clientId);
            return ApiResponseDto.Ok("Documents fetched successfully.", data);
        }

        public async Task<ApiResponseDto> UploadDocumentsAsync(int clientId, ClientDocumentUploadRequestDto request)
        {
            if (request.Documents == null || !request.Documents.Any())
                throw new AppValidationException("No files selected.");

            if (request.DocumentNames.Count != request.Documents.Count)
                throw new AppValidationException("Document names count mismatch.");

            for (int i = 0; i < request.Documents.Count; i++)
            {
                var file = request.Documents[i];
                var docName = request.DocumentNames[i];

                if (file == null || file.Length == 0) continue;

                var ext = Path.GetExtension(file.FileName).ToLower();
                if (!AllowedDocExtensions.Contains(ext))
                    throw new AppValidationException($"Invalid file type for {docName}. Allowed: pdf, jpg, jpeg, png.");

                if (file.Length > MaxDocSize)
                    throw new AppValidationException($"{docName} exceeds 5MB limit.");

                var savedPath = await _fileUploadHelper.SaveFileAsync(file, "uploads/client-documents");
                await _clientRepository.UploadDocumentAsync(clientId, docName, savedPath);
            }

            _logger.LogInformation("Documents uploaded for client {ClientId}", clientId);
            return ApiResponseDto.Ok("Documents uploaded successfully.");
        }

        public async Task<ApiResponseDto> DeleteDocumentAsync(int clientId, int documentId)
        {
            var result = await _clientRepository.DeleteDocumentAsync(clientId, documentId);
            if (!result) throw new NotFoundException("Document not found.");

            return ApiResponseDto.Ok("Document deleted successfully.");
        }

        #endregion

        #region Hospital Search

        public async Task<ApiResponseDto> GetHospitalsAsync(string? country, int? serviceId, int? hospitalId)
        {
            var data = await _clientRepository.GetHospitalsAsync(country, serviceId, hospitalId);
            return ApiResponseDto.Ok("Hospital data fetched successfully.", data);
        }

        #endregion

        #region Client Services

        public async Task<ApiResponseDto> GetServicesAsync()
        {
            var data = await _clientRepository.GetServicesAsync();
            return ApiResponseDto.Ok("Services fetched successfully.", data);
        }

        public async Task<ApiResponseDto> CreateServiceAsync(int clientId, ClientMedicalServiceRequestDto request)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(request.ServiceCategory))
                throw new AppValidationException("Service category is required.");

            if (string.IsNullOrWhiteSpace(request.Service))
                throw new AppValidationException("Service is required.");

            if (string.IsNullOrWhiteSpace(request.ServiceTitle))
                throw new AppValidationException("Service title is required.");

            if (string.IsNullOrWhiteSpace(request.ServiceDate))
                throw new AppValidationException("Service date is required.");

            string? imagePath = null;
            if (request.ServiceImage != null)
                imagePath = await _fileUploadHelper.SaveFileAsync(request.ServiceImage, "uploads/client-services");

            var result = await _clientRepository.CreateServiceAsync(clientId, request, imagePath);
            if (!result) throw new AppValidationException("Failed to create service.");

            return ApiResponseDto.Ok("Service created successfully.");
        }

        public async Task<ApiResponseDto> UpdateServiceAsync(int clientId, ClientMedicalServiceRequestDto request)
        {
            string? imagePath = null;
            if (request.ServiceImage != null)
                imagePath = await _fileUploadHelper.SaveFileAsync(request.ServiceImage, "uploads/client-services");

            var result = await _clientRepository.UpdateServiceAsync(clientId, request, imagePath);
            if (!result) throw new AppValidationException("Failed to update service.");

            return ApiResponseDto.Ok("Service updated successfully.");
        }

        public async Task<ApiResponseDto> DeleteServiceAsync(int serviceId)
        {
            var result = await _clientRepository.DeleteServiceAsync(serviceId);
            if (!result) throw new NotFoundException("Service not found.");

            return ApiResponseDto.Ok("Service deleted successfully.");
        }

        #endregion

        #region Client Packages

        public async Task<ApiResponseDto> GetPackagesAsync(int clientId, int? packageId, int? serviceId)
        {
            var data = await _clientRepository.GetPackagesAsync(clientId, packageId, serviceId);
            return ApiResponseDto.Ok("Packages fetched successfully.", data);
        }

        #endregion

        #region Helpers

        private static string GenerateSlug(string? name, int clientId)
        {
            if (string.IsNullOrWhiteSpace(name))
                return $"profile-{clientId}";

            var slug = name.ToLower()
                           .Replace(" ", "-")
                           .Replace(".", "")
                           .Replace(",", "")
                           .Replace("'", "");

            return $"{slug}-{clientId}";
        }

        #endregion
    }
}