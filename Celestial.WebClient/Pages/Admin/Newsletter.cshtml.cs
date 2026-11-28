using Celestial.WebClient.Services.DTO;
using Celestial.WebClient.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Celestial.WebClient.Pages.Admin;

public class NewsletterModel(IAdminService adminService, IStringLocalizer<SharedResource> localizer) : AdminPageModel
{
    public List<AdminNewsletterItemDto> Items { get; private set; } = new();

    public PaginationMeta Pagination { get; private set; } = new();

    /// <summary>فقط مشترکان فعال یا همه (شامل لغو‌شده‌ها).</summary>
    [BindProperty(SupportsGet = true)] public bool OnlyActive { get; set; }

    [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } = 1;

    public Dictionary<string, string?> FilterRouteValues => new()
    {
        ["onlyActive"] = OnlyActive ? "true" : "false"
    };

    public async Task OnGetAsync()
    {
        await LoadAsync();
    }

    public async Task<IActionResult> OnPostRemoveAsync(string email)
    {
        var result = await adminService.RemoveSubscriptionAsync(email);

        SetStatus(result.HasError ? result.ErrorMessage : localizer["Admin_SubscriberRemoved"], result.HasError);

        return RedirectToPage(new { onlyActive = OnlyActive, pageNumber = PageNumber });
    }

    private async Task LoadAsync()
    {
        var response = await adminService.GetSubscriptionListAsync(PageNumber < 1 ? 1 : PageNumber, 20, OnlyActive);

        if (response.HasError)
        {
            SetStatus(response.ErrorMessage, true);
            return;
        }

        Items = response.Items;
        Pagination = response.Pagination;
    }
}
