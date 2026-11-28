using Celestial.WebClient.Services.DTO;

namespace Celestial.WebClient.Services.Interface;

/// <summary>سرویس ناحیه‌ی مدیریت؛ صفحات پنل فقط با این قرارداد کار می‌کنند.</summary>
public interface IAdminService
{
    Task<AdminDashboardResDto> GetDashboardAsync(string language, int monthsBack = 12);

    Task<AdminBookingListResDto> GetBookingListAsync(AdminBookingListReqDto request);
    Task<ApiMessageResDto> UpdateBookingStatusAsync(UpdateBookingStatusReqDto request);

    Task<AdminUserListResDto> GetUserListAsync(AdminUserListReqDto request);

    Task<AdminContactListResDto> GetContactListAsync();
    Task<ApiMessageResDto> RemoveContactAsync(long id);

    Task<AdminNewsletterListResDto> GetSubscriptionListAsync(int pageNumber, int pageSize, bool onlyActive = false);
    Task<ApiMessageResDto> RemoveSubscriptionAsync(string email);

    Task<AdminFaqListResDto> GetFaqListAsync(string language);
    Task<ApiMessageResDto> AddFaqAsync(AdminFaqSaveReqDto request);
    Task<ApiMessageResDto> UpdateFaqAsync(AdminFaqSaveReqDto request);
    Task<ApiMessageResDto> RemoveFaqAsync(long id);

    Task<AdminCommentListResDto> GetCommentListAsync(AdminCommentListReqDto request);
    Task<ApiMessageResDto> ConfirmCommentAsync(long id);
    Task<ApiMessageResDto> RemoveCommentAsync(long id);
}
