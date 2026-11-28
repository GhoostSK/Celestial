using Celestial.WebClient.Services.Extensions;

namespace Celestial.WebClient.Services.DTO;

// ---------------------- Dashboard ----------------------

public sealed class AdminDashboardResDto : ServiceResContextBase
{
    public AdminCountersDto Counters { get; set; } = new();
    public AdminBookingSummaryDto Bookings { get; set; } = new();
    public List<TourBookingItemDto> RecentBookings { get; set; } = new();
    public List<AdminContactItemDto> RecentMessages { get; set; } = new();
}

public sealed class AdminCountersDto
{
    public int Tours { get; set; }
    public int Hotels { get; set; }
    public int Blogs { get; set; }
    public int Visas { get; set; }
    public int Faqs { get; set; }
    public int Bookings { get; set; }
    public int Subscribers { get; set; }
    public int Messages { get; set; }
    public int Travelers { get; set; }
}

public sealed class AdminBookingSummaryDto
{
    public int TotalBookings { get; set; }
    public int TotalPassengers { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal ConfirmedRevenue { get; set; }
    public List<AdminBookingStatusCountDto> StatusCounts { get; set; } = new();
    public List<AdminMonthlyPointDto> MonthlyTrend { get; set; } = new();
}

public sealed class AdminBookingStatusCountDto
{
    public BookingStatus BookingStatus { get; set; }
    public int Count { get; set; }
}

public sealed class AdminMonthlyPointDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int Count { get; set; }
    public decimal Revenue { get; set; }
}

public sealed class AdminContactItemDto
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

// ---------------------- Bookings ----------------------

public sealed class AdminBookingListReqDto
{
    public List<BookingStatus> BookingStatus { get; set; } = new();
    public string? BookingCode { get; set; }
    public string? PhoneNumber { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 15;
}

public sealed class AdminBookingListResDto : ServiceResContextBase
{
    public List<TourBookingItemDto> Items { get; set; } = new();
    public PaginationMeta Pagination { get; set; } = new();
}

public sealed class UpdateBookingStatusReqDto
{
    public long Id { get; set; }
    public BookingStatus BookingStatus { get; set; }
}

// ---------------------- Users ----------------------

public sealed class AdminUserListReqDto
{
    public string? Search { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public sealed class AdminUserListResDto : ServiceResContextBase
{
    public List<AdminUserItemDto> Items { get; set; } = new();
    public List<string> AvailableRoles { get; set; } = new();
    public PaginationMeta Pagination { get; set; } = new();
}

public sealed class AdminUserItemDto
{
    public string Id { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool PhoneNumberConfirmed { get; set; }
    public List<string> Roles { get; set; } = new();

    public string FullName => string.IsNullOrWhiteSpace($"{Name}{LastName}") ? UserName : $"{Name} {LastName}".Trim();
}

// ---------------------- Messages / Newsletter ----------------------

public sealed class AdminContactListResDto : ServiceResContextBase
{
    public List<AdminContactItemDto> ContactUsList { get; set; } = new();
}

public sealed class AdminNewsletterListResDto : ServiceResContextBase
{
    public List<AdminNewsletterItemDto> Items { get; set; } = new();
    public PaginationMeta Pagination { get; set; } = new();
}

public sealed class AdminNewsletterItemDto
{
    public long Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UnsubscribedAt { get; set; }
}

// ---------------------- FAQ ----------------------

public sealed class AdminFaqListResDto : ServiceResContextBase
{
    public List<AdminFaqItemDto> Items { get; set; } = new();
}

public sealed class AdminFaqItemDto
{
    public long Id { get; set; }
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool Published { get; set; }
}

public sealed class AdminFaqSaveReqDto
{
    public long Id { get; set; }
    public int DisplayOrder { get; set; }
    public bool Published { get; set; } = true;
    public List<AdminFaqTranslationDto> LocalizedProperty { get; set; } = new();
}

public sealed class AdminFaqTranslationDto
{
    public string Language { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
}

// ---------------------- Comments ----------------------

public sealed class AdminCommentListReqDto
{
    public string Language { get; set; } = "fa";
    public bool? IsConfirmed { get; set; }
    public CommentKeyGroupType? KeyGroup { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public sealed class AdminCommentListResDto : ServiceResContextBase
{
    public List<AdminCommentItemDto> Items { get; set; } = new();
    public int TotalRecord { get; set; }
    public int PendingCount { get; set; }
    public PaginationMeta Pagination { get; set; } = new();
}

public sealed class AdminCommentItemDto
{
    public long Id { get; set; }
    public CommentKeyGroupType KeyGroup { get; set; }
    public long EntityId { get; set; }
    public string EntityTitle { get; set; } = string.Empty;
    public string EntitySlug { get; set; } = string.Empty;
    public string CommentText { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public bool IsConfirmed { get; set; }
    public long? ParentCommentId { get; set; }
    public DateTimeOffset RegisteredAt { get; set; }
}
