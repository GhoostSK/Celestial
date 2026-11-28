using Celestial.WebClient.Services.DTO;
using Celestial.WebClient.Services.Extensions;
using Celestial.WebClient.Services.Interface;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Celestial.Agency.WebClient.Pages;

/// <summary>
///     صفحه‌ی «درباره ما». بخش مقاله‌های پایین صفحه پیش‌تر نمونه‌ی ثابت قالب بود و
///     اکنون از همان اندپوینت تازه‌ترین مقاله‌های API پر می‌شود.
/// </summary>
public class AboutModel(IBlogService blogService) : PageModel
{
    public string CurrentLanguage { get; private set; } = GetCurrentLang.Execute();

    public List<LatestBlogItemDto> LatestBlogs { get; private set; } = new();

    public async Task OnGetAsync()
    {
        CurrentLanguage = GetCurrentLang.Execute();

        var response = await blogService.GetLatestBlogListAsync(new GetLatestBlogListReqDto
        {
            Language = CurrentLanguage,
            Count = 4
        });

        if (!response.HasError)
            LatestBlogs = response.Items;
    }
}
