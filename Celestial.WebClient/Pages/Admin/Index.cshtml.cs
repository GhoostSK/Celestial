using Celestial.WebClient.Services.DTO;
using Celestial.WebClient.Services.Interface;

namespace Celestial.WebClient.Pages.Admin;

public class IndexModel(IAdminService adminService) : AdminPageModel
{
    public AdminDashboardResDto Dashboard { get; private set; } = new();

    /// <summary>وقتی API در دسترس نباشد، صفحه با پیام خطا و اعداد صفر رندر می‌شود.</summary>
    public string? LoadError { get; private set; }

    public async Task OnGetAsync()
    {
        var response = await adminService.GetDashboardAsync(CurrentLanguage);

        if (response.HasError)
        {
            LoadError = response.ErrorMessage;
            return;
        }

        Dashboard = response;
    }
}
