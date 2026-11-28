using Celestial.WebClient.Services.DTO;
using Celestial.WebClient.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Celestial.WebClient.Pages.Admin;

public class TravelersModel(IAdminService adminService) : AdminPageModel
{
    public List<AdminUserItemDto> Items { get; private set; } = new();

    public PaginationMeta Pagination { get; private set; } = new();

    [BindProperty(SupportsGet = true)] public string? Search { get; set; }

    [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } = 1;

    public Dictionary<string, string?> FilterRouteValues => new() { ["search"] = Search };

    public async Task OnGetAsync()
    {
        var response = await adminService.GetUserListAsync(new AdminUserListReqDto
        {
            Search = Search,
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
    }
}
