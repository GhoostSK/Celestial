using System.Text.RegularExpressions;

namespace Celestial.WebClient.Services.Extensions;

public static class HtmlTextExtensions
{
    private static readonly Regex TagPattern = new("<.*?>", RegexOptions.Compiled | RegexOptions.Singleline);

    /// <summary>
    ///     متن ساده‌ی یک محتوای HTML را برای پیش‌نمایش در جدول‌های پنل برمی‌گرداند.
    ///     خروجی فقط برای نمایش کوتاه است و جای رندر کامل محتوا را نمی‌گیرد.
    /// </summary>
    public static string ToPlainText(this string? html, int maxLength = 160)
    {
        if (string.IsNullOrWhiteSpace(html))
            return string.Empty;

        var text = System.Net.WebUtility.HtmlDecode(TagPattern.Replace(html, " "));
        text = Regex.Replace(text, @"\s+", " ").Trim();

        return text.Length <= maxLength ? text : text[..maxLength].TrimEnd() + "…";
    }
}
