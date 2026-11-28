using Celestial.WebClient.Services.DTO;
using Celestial.WebClient.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Celestial.WebClient.Pages.Admin;

public class MessagesModel(IAdminService adminService, IStringLocalizer<SharedResource> localizer) : AdminPageModel
{
    public List<AdminContactItemDto> Items { get; private set; } = new();

    public async Task OnGetAsync()
    {
        await LoadAsync();
    }

    public async Task<IActionResult> OnPostRemoveAsync(long id)
    {
        var result = await adminService.RemoveContactAsync(id);

        SetStatus(result.HasError ? result.ErrorMessage : localizer["Admin_MessageRemoved"], result.HasError);

        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        var response = await adminService.GetContactListAsync();

        if (response.HasError)
        {
            SetStatus(response.ErrorMessage, true);
            return;
        }

        // تازه‌ترین پیام‌ها بالای فهرست
        Items = response.ContactUsList.OrderByDescending(item => item.CreatedAt).ToList();
    }
}
