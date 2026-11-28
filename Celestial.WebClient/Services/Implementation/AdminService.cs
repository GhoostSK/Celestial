using Celestial.WebClient.Services.ApiClients.Admin;
using Celestial.WebClient.Services.DTO;
using Celestial.WebClient.Services.Interface;

namespace Celestial.WebClient.Services.Implementation;

/// <inheritdoc />
public class AdminService(AdminApiClient apiClient) : IAdminService
{
    public Task<AdminDashboardResDto> GetDashboardAsync(string language, int monthsBack = 12)
    {
        return apiClient.GetDashboardAsync(language, monthsBack);
    }

    public Task<AdminBookingListResDto> GetBookingListAsync(AdminBookingListReqDto request)
    {
        return apiClient.GetBookingListAsync(request);
    }

    public Task<ApiMessageResDto> UpdateBookingStatusAsync(UpdateBookingStatusReqDto request)
    {
        return apiClient.UpdateBookingStatusAsync(request);
    }

    public Task<AdminUserListResDto> GetUserListAsync(AdminUserListReqDto request)
    {
        return apiClient.GetUserListAsync(request);
    }

    public Task<AdminContactListResDto> GetContactListAsync()
    {
        return apiClient.GetContactListAsync();
    }

    public Task<ApiMessageResDto> RemoveContactAsync(long id)
    {
        return apiClient.RemoveContactAsync(id);
    }

    public Task<AdminNewsletterListResDto> GetSubscriptionListAsync(int pageNumber, int pageSize,
        bool onlyActive = false)
    {
        return apiClient.GetSubscriptionListAsync(pageNumber, pageSize, onlyActive);
    }

    public Task<ApiMessageResDto> RemoveSubscriptionAsync(string email)
    {
        return apiClient.RemoveSubscriptionAsync(email);
    }

    public Task<AdminFaqListResDto> GetFaqListAsync(string language)
    {
        return apiClient.GetFaqListAsync(language);
    }

    public Task<ApiMessageResDto> AddFaqAsync(AdminFaqSaveReqDto request)
    {
        return apiClient.AddFaqAsync(request);
    }

    public Task<ApiMessageResDto> UpdateFaqAsync(AdminFaqSaveReqDto request)
    {
        return apiClient.UpdateFaqAsync(request);
    }

    public Task<ApiMessageResDto> RemoveFaqAsync(long id)
    {
        return apiClient.RemoveFaqAsync(id);
    }

    public Task<AdminCommentListResDto> GetCommentListAsync(AdminCommentListReqDto request)
    {
        return apiClient.GetCommentListAsync(request);
    }

    public Task<ApiMessageResDto> ConfirmCommentAsync(long id)
    {
        return apiClient.ConfirmCommentAsync(id);
    }

    public Task<ApiMessageResDto> RemoveCommentAsync(long id)
    {
        return apiClient.RemoveCommentAsync(id);
    }
}
