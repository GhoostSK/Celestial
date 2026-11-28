namespace Celestial.WebClient.Services.Extensions;

/// <summary>
///     اطلاعات تماس سایت که در سربرگ و پابرگ نمایش داده می‌شود.
///     پیش‌تر این مقادیر داخل قالب سخت‌کد شده بودند و با آدرس سایت دموی قالب پر شده بود.
/// </summary>
public sealed class SiteContactOptions
{
    public const string SectionName = "SiteContact";

    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    /// <summary>پیوند نقشه برای نشانی دفتر؛ متن نشانی از منابع زبانی خوانده می‌شود.</summary>
    public string MapUrl { get; set; } = string.Empty;
}
