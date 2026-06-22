namespace MedicostReact.Server.Services
{
    public interface INotificationEventService
    {
        Task OnLeadAssignedAsync(int assignedToUserId, int leadId, string patientName);
        Task OnEstimateCreatedAsync(int hospitalUserId, int estimateId, string packageName);
        Task OnPackageApprovedAsync(int hospitalUserId, int packageId, string packageName);
        Task OnPackageRejectedAsync(int hospitalUserId, int packageId, string rejectReason);
        Task OnPackageRevisionAsync(int hospitalUserId, int packageId, string remarks);
    }
}
