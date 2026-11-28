using Celestial.WebClient.Services.DTO;

namespace Celestial.WebClient.Pages.Admin;

/// <summary>
///     ورودی پارشال صفحه‌بندی پنل. <see cref="RouteValues" /> فیلترهای جاری را حمل می‌کند
///     تا با جابه‌جایی بین صفحه‌ها از دست نروند.
/// </summary>
public sealed class AdminPagerModel
{
    public required PaginationMeta Pagination { get; init; }

    public required string PageName { get; init; }

    public Dictionary<string, string?> RouteValues { get; init; } = new();
}
