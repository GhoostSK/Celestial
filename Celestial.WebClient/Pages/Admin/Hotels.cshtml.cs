using Celestial.WebClient.Services.DTO;
using Celestial.WebClient.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Celestial.WebClient.Pages.Admin;

/// <summary>فهرست هتل‌ها در پنل مدیریت.</summary>
public class HotelsModel(IHotelService hotelService) : AdminPageModel
{
    public List<HotelListItemDto> Items { get; private set; } = new();

    public PaginationMeta Pagination { get; private set; } = new();

    [BindProperty(SupportsGet = true)] public string? Title { get; set; }

    [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } = 1;

    public Dictionary<string, string?> FilterRouteValues => new() { ["title"] = Title };

    public async Task OnGetAsync()
    {
        var response = await hotelService.GetHotelListAsync(new GetHotelListReqDto
        {
            Language = CurrentLanguage,
            Title = Title,
            PageNumber = PageNumber < 1 ? 1 : PageNumber,
            PageSize = 15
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
