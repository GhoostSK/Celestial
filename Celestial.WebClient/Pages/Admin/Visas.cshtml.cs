using Celestial.WebClient.Services.DTO;
using Celestial.WebClient.Services.Interface;

namespace Celestial.WebClient.Pages.Admin;

/// <summary>
///     فهرست ویزاها در پنل مدیریت. اندپوینت عمومی ویزا شمار کل را برنمی‌گرداند،
///     بنابراین کل فهرست در یک صفحه خوانده می‌شود (تعداد ویزاها کم است).
/// </summary>
public class VisasModel(IVisaService visaService) : AdminPageModel
{
    public List<VisaListItemDto> Items { get; private set; } = new();

    public async Task OnGetAsync()
    {
        var response = await visaService.GetVisaListAsync(new GetVisaListReqDto
        {
            Language = CurrentLanguage,
            PageNumber = 1,
            PageSize = 100
        });

        if (response.HasError)
        {
            SetStatus(response.ErrorMessage, true);
            return;
        }

        Items = response.Items;
    }
}
