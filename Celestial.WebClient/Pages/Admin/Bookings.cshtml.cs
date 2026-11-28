using Celestial.WebClient.Services.DTO;
using Celestial.WebClient.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Celestial.WebClient.Pages.Admin;

public class BookingsModel(IAdminService adminService, IStringLocalizer<SharedResource> localizer) : AdminPageModel
{
    public List<TourBookingItemDto> Items { get; private set; } = new();

    public PaginationMeta Pagination { get; private set; } = new();

    [BindProperty(SupportsGet = true)] public BookingStatus? Status { get; set; }

    [BindProperty(SupportsGet = true)] public string? BookingCode { get; set; }

    [BindProperty(SupportsGet = true)] public string? PhoneNumber { get; set; }

    [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } = 1;

    /// <summary>فیلترهای جاری تا در پیوندهای صفحه‌بندی حفظ شوند.</summary>
    public Dictionary<string, string?> FilterRouteValues => new()
    {
        ["status"] = Status?.ToString(),
        ["bookingCode"] = BookingCode,
        ["phoneNumber"] = PhoneNumber
    };

    public async Task OnGetAsync()
    {
        await LoadAsync();
    }

    public async Task<IActionResult> OnPostUpdateStatusAsync(long id, BookingStatus bookingStatus)
    {
        var result = await adminService.UpdateBookingStatusAsync(new UpdateBookingStatusReqDto
        {
            Id = id,
            BookingStatus = bookingStatus
        });

        SetStatus(
            result.HasError ? result.ErrorMessage : localizer["Admin_BookingStatusUpdated"],
            result.HasError);

        return RedirectToPage(new
        {
            status = Status?.ToString(),
            bookingCode = BookingCode,
            phoneNumber = PhoneNumber,
            pageNumber = PageNumber
        });
    }

    private async Task LoadAsync()
    {
        var request = new AdminBookingListReqDto
        {
            BookingCode = BookingCode,
            PhoneNumber = PhoneNumber,
            PageNumber = PageNumber < 1 ? 1 : PageNumber,
            PageSize = 15
        };

        if (Status.HasValue)
            request.BookingStatus.Add(Status.Value);

        var response = await adminService.GetBookingListAsync(request);

        if (response.HasError)
        {
            SetStatus(response.ErrorMessage, true);
            return;
        }

        Items = response.Items;
        Pagination = response.Pagination;
    }
}
