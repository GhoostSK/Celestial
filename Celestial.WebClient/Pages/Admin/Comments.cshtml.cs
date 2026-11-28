using Celestial.WebClient.Services.DTO;
using Celestial.WebClient.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Celestial.WebClient.Pages.Admin;

public class CommentsModel(IAdminService adminService, IStringLocalizer<SharedResource> localizer) : AdminPageModel
{
    public List<AdminCommentItemDto> Items { get; private set; } = new();

    public PaginationMeta Pagination { get; private set; } = new();

    public int PendingCount { get; private set; }

    /// <summary>null یعنی همه، false یعنی در انتظار تأیید، true یعنی تأییدشده.</summary>
    [BindProperty(SupportsGet = true)] public bool? IsConfirmed { get; set; }

    [BindProperty(SupportsGet = true)] public CommentKeyGroupType? KeyGroup { get; set; }

    [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } = 1;

    public Dictionary<string, string?> FilterRouteValues => new()
    {
        ["isConfirmed"] = IsConfirmed?.ToString().ToLowerInvariant(),
        ["keyGroup"] = KeyGroup?.ToString()
    };

    public async Task OnGetAsync()
    {
        await LoadAsync();
    }

    public async Task<IActionResult> OnPostConfirmAsync(long id)
    {
        var result = await adminService.ConfirmCommentAsync(id);

        SetStatus(result.HasError ? result.ErrorMessage : localizer["Admin_CommentConfirmed"], result.HasError);

        return RedirectToCurrentFilters();
    }

    public async Task<IActionResult> OnPostRemoveAsync(long id)
    {
        var result = await adminService.RemoveCommentAsync(id);

        SetStatus(result.HasError ? result.ErrorMessage : localizer["Admin_CommentRemoved"], result.HasError);

        return RedirectToCurrentFilters();
    }

    private IActionResult RedirectToCurrentFilters()
    {
        return RedirectToPage(new
        {
            isConfirmed = IsConfirmed,
            keyGroup = KeyGroup?.ToString(),
            pageNumber = PageNumber
        });
    }

    private async Task LoadAsync()
    {
        var response = await adminService.GetCommentListAsync(new AdminCommentListReqDto
        {
            Language = CurrentLanguage,
            IsConfirmed = IsConfirmed,
            KeyGroup = KeyGroup,
            PageNumber = PageNumber < 1 ? 1 : PageNumber,
            PageSize = 20
        });

        if (response.HasError)
        {
            SetStatus(response.ErrorMessage, true);
            return;
        }

        Items = response.Items;
        Pagination = response.Pagination;
        PendingCount = response.PendingCount;
    }
}
