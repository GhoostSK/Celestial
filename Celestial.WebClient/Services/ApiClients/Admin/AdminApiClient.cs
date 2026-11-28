using Celestial.WebClient.Services.ApiClients.Base;
using Celestial.WebClient.Services.DTO;
using Celestial.WebClient.Services.Extensions;

namespace Celestial.WebClient.Services.ApiClients.Admin;

/// <summary>
///     تمام فراخوانی‌های ناحیه‌ی مدیریت. اندپوینت‌های این ناحیه با مسیر
///     <c>/api/Admin/{controller}/{action}</c> و با توکن مدیر فراخوانی می‌شوند.
/// </summary>
public class AdminApiClient(HttpJsonClient httpClient)
{
    // ---------------------- Dashboard ----------------------

    public async Task<AdminDashboardResDto> GetDashboardAsync(string language, int monthsBack = 12)
    {
        var query = new ApiQueryBuilder()
            .Add("language", language)
            .Add("monthsBack", monthsBack);

        return await httpClient.GetAsync<AdminDashboardResDto>($"/api/Admin/Dashboard/GetSummary{query}");
    }

    // ---------------------- Bookings ----------------------

    public async Task<AdminBookingListResDto> GetBookingListAsync(AdminBookingListReqDto request)
    {
        var query = new ApiQueryBuilder()
            .Add("BookingCode", request.BookingCode)
            .Add("PhoneNumber", request.PhoneNumber)
            .Add("PageNumber", request.PageNumber)
            .Add("PageSize", request.PageSize);

        foreach (var status in request.BookingStatus)
            query.Add("BookingStatus", status.ToString());

        return await httpClient.GetAsync<AdminBookingListResDto>($"/api/Admin/Booking/GetBookingList{query}");
    }

    public async Task<ApiMessageResDto> UpdateBookingStatusAsync(UpdateBookingStatusReqDto request)
    {
        return await httpClient.PutForMessageAsync("/api/Admin/Booking/UpdateBookingStatus", request);
    }

    // ---------------------- Users ----------------------

    public async Task<AdminUserListResDto> GetUserListAsync(AdminUserListReqDto request)
    {
        var query = new ApiQueryBuilder()
            .Add("search", request.Search)
            .Add("pageNumber", request.PageNumber)
            .Add("pageSize", request.PageSize);

        return await httpClient.GetAsync<AdminUserListResDto>($"/api/Admin/Account/GetUserList{query}");
    }

    // ---------------------- Messages ----------------------

    public async Task<AdminContactListResDto> GetContactListAsync()
    {
        return await httpClient.GetAsync<AdminContactListResDto>("/api/Admin/ContactUs/GetContactUsList");
    }

    public async Task<ApiMessageResDto> RemoveContactAsync(long id)
    {
        var query = new ApiQueryBuilder().Add("contactUsId", id);
        return await httpClient.DeleteForMessageAsync($"/api/Admin/ContactUs/RemoveContactUs{query}");
    }

    // ---------------------- Newsletter ----------------------

    public async Task<AdminNewsletterListResDto> GetSubscriptionListAsync(int pageNumber, int pageSize,
        bool onlyActive = false)
    {
        var query = new ApiQueryBuilder()
            .Add("OnlyActive", onlyActive, false)
            .Add("PageNumber", pageNumber)
            .Add("PageSize", pageSize);

        return await httpClient.GetAsync<AdminNewsletterListResDto>(
            $"/api/Admin/Newsletter/GetSubscriptionList{query}");
    }

    public async Task<ApiMessageResDto> RemoveSubscriptionAsync(string email)
    {
        var query = new ApiQueryBuilder().Add("Email", email);
        return await httpClient.DeleteForMessageAsync($"/api/Admin/Newsletter/RemoveSubscription{query}");
    }

    // ---------------------- FAQ ----------------------

    public async Task<AdminFaqListResDto> GetFaqListAsync(string language)
    {
        var query = new ApiQueryBuilder().Add("language", language);
        return await httpClient.GetAsync<AdminFaqListResDto>($"/api/Admin/Faq/GetFaqList{query}");
    }

    public async Task<ApiMessageResDto> AddFaqAsync(AdminFaqSaveReqDto request)
    {
        return await httpClient.PostForMessageAsync("/api/Admin/Faq/AddFaq", request);
    }

    public async Task<ApiMessageResDto> UpdateFaqAsync(AdminFaqSaveReqDto request)
    {
        return await httpClient.PutForMessageAsync("/api/Admin/Faq/UpdateFaq", request);
    }

    public async Task<ApiMessageResDto> RemoveFaqAsync(long id)
    {
        var query = new ApiQueryBuilder().Add("Id", id);
        return await httpClient.DeleteForMessageAsync($"/api/Admin/Faq/RemoveFaq{query}");
    }

    // ---------------------- Comments ----------------------

    public async Task<AdminCommentListResDto> GetCommentListAsync(AdminCommentListReqDto request)
    {
        var query = new ApiQueryBuilder()
            .Add("language", request.Language)
            .Add("pageNumber", request.PageNumber)
            .Add("pageSize", request.PageSize);

        if (request.IsConfirmed.HasValue)
            query.Add("isConfirmed", request.IsConfirmed.Value, false);

        if (request.KeyGroup.HasValue)
            query.Add("keyGroup", request.KeyGroup.Value.ToString());

        return await httpClient.GetAsync<AdminCommentListResDto>($"/api/Admin/Comment/GetCommentList{query}");
    }

    public async Task<ApiMessageResDto> ConfirmCommentAsync(long id)
    {
        return await httpClient.PostForMessageAsync("/api/Admin/Comment/ConfirmComment", new { EntityId = id });
    }

    public async Task<ApiMessageResDto> RemoveCommentAsync(long id)
    {
        var query = new ApiQueryBuilder().Add("id", id);
        return await httpClient.DeleteForMessageAsync($"/api/Admin/Comment/RemoveComment{query}");
    }
}
