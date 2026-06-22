using MedicostReact.Server.DTOs.Request;
using MedicostReact.Server.Repositories;
using MedicostReact.Server.Services;

public class NotificationEventService : INotificationEventService
{
    private readonly IRoleRepository _roleRepository;

    public NotificationEventService(IRoleRepository roleRepository)
    {
        _roleRepository = roleRepository;
    }

    public async Task OnLeadAssignedAsync(int assignedToUserId, int leadId, string patientName)
    {
        await _roleRepository.CreateNotificationAsync(new NotificationRequestDto
        {
            UserId = assignedToUserId,
            Title = "New Lead Assigned",
            Message = $"Lead #{leadId} ({patientName}) aapko assign kiya gaya hai.",
            ModuleName = "Lead",
            ReferenceId = leadId
        });
    }

    public async Task OnEstimateCreatedAsync(int hospitalUserId, int estimateId, string packageName)
    {
        await _roleRepository.CreateNotificationAsync(new NotificationRequestDto
        {
            UserId = hospitalUserId,
            Title = "Estimate Created",
            Message = $"'{packageName}' ke liye estimate #{estimateId} create hua hai.",
            ModuleName = "Estimate",
            ReferenceId = estimateId
        });
    }

    public async Task OnPackageApprovedAsync(int hospitalUserId, int packageId, string packageName)
    {
        await _roleRepository.CreateNotificationAsync(new NotificationRequestDto
        {
            UserId = hospitalUserId,
            Title = "Package Approved",
            Message = $"Aapka package '{packageName}' (#{packageId}) approve ho gaya, ab active hai.",
            ModuleName = "PackageModeration",
            ReferenceId = packageId
        });
    }

    public async Task OnPackageRejectedAsync(int hospitalUserId, int packageId, string rejectReason)
    {
        await _roleRepository.CreateNotificationAsync(new NotificationRequestDto
        {
            UserId = hospitalUserId,
            Title = "Package Rejected",
            Message = $"Package #{packageId} reject hua hai. Reason: {rejectReason}",
            ModuleName = "PackageModeration",
            ReferenceId = packageId
        });
    }

    public async Task OnPackageRevisionAsync(int hospitalUserId, int packageId, string remarks)
    {
        await _roleRepository.CreateNotificationAsync(new NotificationRequestDto
        {
            UserId = hospitalUserId,
            Title = "Package Revision Required",
            Message = $"Package #{packageId} mein changes required hain. Remarks: {remarks}",
            ModuleName = "PackageModeration",
            ReferenceId = packageId
        });
    }
}