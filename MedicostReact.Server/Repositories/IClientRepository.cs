using MedicostReact.Server.DTOs.Request;

namespace MedicostReact.Server.Repositories
{
    public interface IClientRepository
    {
        #region Client Profile
        Task<object> GetProfileAsync(int clientId, int hospitalId);
        Task<bool> ProfileExistsAsync(int clientId);
        Task<bool> CreateProfileAsync(int clientId, int hospitalId, ClientProfileRequestDto request, string? logoPath);
        Task<bool> UpdateProfileAsync(int clientId, int hospitalId, ClientProfileRequestDto request, string? logoPath);
        Task<bool> DeleteProfileAsync(int clientId, int hospitalId);
        Task<string?> GetSlugByProfileIdAsync(int profileId);
        #endregion

        #region Client Documents
        Task<object> GetDocumentsAsync(int clientId);
        Task<bool> UploadDocumentAsync(int clientId, string documentName, string? filePath);
        Task<bool> DeleteDocumentAsync(int clientId, int documentId);
        #endregion

        #region Hospital Search
        Task<object> GetHospitalsAsync(string? country, int? serviceId, int? hospitalId);
        #endregion

        #region Client Services
        Task<object> GetServicesAsync();
        Task<bool> CreateServiceAsync(int clientId, ClientMedicalServiceRequestDto request, string? imagePath);
        Task<bool> UpdateServiceAsync(int clientId, ClientMedicalServiceRequestDto request, string? imagePath);
        Task<bool> DeleteServiceAsync(int serviceId);
        #endregion

        #region Client Packages
        Task<object> GetPackagesAsync(int clientId, int? packageId, int? serviceId);
        #endregion
    }
}