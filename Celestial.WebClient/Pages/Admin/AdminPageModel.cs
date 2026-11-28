using Celestial.WebClient.Services.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Celestial.WebClient.Pages.Admin;

/// <summary>
///     پایه‌ی تمام صفحات پنل مدیریت. دسترسی را به نقش Admin محدود می‌کند و
///     زبان جاری را در اختیار صفحه می‌گذارد تا فراخوانی‌های API چندزبانه بمانند.
/// </summary>
[Authorize(Roles = "Admin")]
public abstract class AdminPageModel : PageModel
{
    public string CurrentLanguage => GetCurrentLang.Execute();

    /// <summary>پیام موفقیت یا خطایی که بالای صفحه نمایش داده می‌شود.</summary>
    [TempData] public string? StatusMessage { get; set; }

    [TempData] public bool StatusIsError { get; set; }

    protected void SetStatus(string message, bool isError = false)
    {
        StatusMessage = message;
        StatusIsError = isError;
    }
}
