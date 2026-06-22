using MedicostReact.Server.DTOs.Request;
using MedicostReact.Server.DTOs.Response;

namespace MedicostReact.Server.Services
{
    public interface IClientService
    {
        #region Client Profile
        Task<ApiResponseDto> GetProfileAsync(int clientId, int hospitalId);
        Task<ApiResponseDto> CreateProfileAsync(int clientId, int hospitalId, ClientProfileRequestDto request);
        Task<ApiResponseDto> UpdateProfileAsync(int clientId, int hospitalId, ClientProfileRequestDto request);
        Task<ApiResponseDto> DeleteProfileAsync(int clientId, int hospitalId);
        #endregion

        #region Client Documents
        Task<ApiResponseDto> GetDocumentsAsync(int clientId);
        Task<ApiResponseDto> UploadDocumentsAsync(int clientId, ClientDocumentUploadRequestDto request);
        Task<ApiResponseDto> DeleteDocumentAsync(int clientId, int documentId);
        #endregion

        #region Hospital Search
        Task<ApiResponseDto> GetHospitalsAsync(string? country, int? serviceId, int? hospitalId);
        #endregion

        #region Client Services
        Task<ApiResponseDto> GetServicesAsync();
        Task<ApiResponseDto> CreateServiceAsync(int clientId, ClientMedicalServiceRequestDto request);
        Task<ApiResponseDto> UpdateServiceAsync(int clientId, ClientMedicalServiceRequestDto request);
        Task<ApiResponseDto> DeleteServiceAsync(int serviceId);
        #endregion

        #region Client Packages
        Task<ApiResponseDto> GetPackagesAsync(int clientId, int? packageId, int? serviceId);
        #endregion
    }
}