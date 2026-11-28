using Celestial.WebClient.Services.DTO;
using Celestial.WebClient.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Celestial.WebClient.Pages.Admin;

public class FaqsModel(IAdminService adminService, IStringLocalizer<SharedResource> localizer) : AdminPageModel
{
    /// <summary>زبان‌هایی که محتوای آن‌ها در فرم گرفته می‌شود.</summary>
    public static readonly string[] Languages = { "fa", "en", "ar", "ru" };

    public List<AdminFaqItemDto> Items { get; private set; } = new();

    /// <summary>شناسه‌ی آیتمی که در حال ویرایش است؛ صفر یعنی افزودن مورد تازه.</summary>
    [BindProperty(SupportsGet = true)] public long EditId { get; set; }

    [BindProperty] public AdminFaqSaveReqDto Input { get; set; } = new();

    public async Task OnGetAsync()
    {
        await LoadAsync();
        PrepareInput();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        // ترجمه‌های خالی ارسال نمی‌شوند تا رکورد بی‌محتوا در جدول ترجمه ساخته نشود
        Input.LocalizedProperty = Input.LocalizedProperty
            .Where(item => !string.IsNullOrWhiteSpace(item.Question) || !string.IsNullOrWhiteSpace(item.Answer))
            .ToList();

        if (Input.LocalizedProperty.Count == 0)
        {
            SetStatus(localizer["Admin_FaqContentRequired"], true);
            return RedirectToPage(new { editId = Input.Id });
        }

        var result = Input.Id > 0
            ? await adminService.UpdateFaqAsync(Input)
            : await adminService.AddFaqAsync(Input);

        SetStatus(result.HasError ? result.ErrorMessage : localizer["Admin_FaqSaved"], result.HasError);

        return result.HasError
            ? RedirectToPage(new { editId = Input.Id })
            : RedirectToPage();
    }

    public async Task<IActionResult> OnPostRemoveAsync(long id)
    {
        var result = await adminService.RemoveFaqAsync(id);

        SetStatus(result.HasError ? result.ErrorMessage : localizer["Admin_FaqRemoved"], result.HasError);

        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        var response = await adminService.GetFaqListAsync(CurrentLanguage);

        if (response.HasError)
        {
            SetStatus(response.ErrorMessage, true);
            return;
        }

        Items = response.Items.OrderBy(item => item.DisplayOrder).ToList();
    }

    /// <summary>
    ///     فرم همیشه برای هر چهار زبان یک ردیف دارد. در حالت ویرایش، پرسش و پاسخ
    ///     زبان جاری از فهرست پر می‌شود؛ بقیه‌ی زبان‌ها خالی می‌مانند و تنها در صورت
    ///     پر شدن ارسال می‌شوند، چون API فقط زبان جاری را برمی‌گرداند.
    /// </summary>
    private void PrepareInput()
    {
        var editing = EditId > 0 ? Items.FirstOrDefault(item => item.Id == EditId) : null;

        Input = new AdminFaqSaveReqDto
        {
            Id = editing?.Id ?? 0,
            DisplayOrder = editing?.DisplayOrder ?? (Items.Count == 0 ? 1 : Items.Max(i => i.DisplayOrder) + 1),
            Published = editing?.Published ?? true,
            LocalizedProperty = Languages.Select(language => new AdminFaqTranslationDto
            {
                Language = language,
                Question = language == CurrentLanguage ? editing?.Question ?? string.Empty : string.Empty,
                Answer = language == CurrentLanguage ? editing?.Answer ?? string.Empty : string.Empty
            }).ToList()
        };
    }
}
