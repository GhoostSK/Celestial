using Celestial.Agency.Core.DAL.Repositories.Booking.Model;
using Celestial.Agency.Service.Command.Booking;
using Celestial.SharedKernel.Common;
using Celestial.SharedKernel.Domain;
using MediatR;

namespace Celestial.Agency.Service.Command.Dashboard;

public sealed class GetAdminDashboardCommandReq : BaseEntity, IRequest<GetAdminDashboardCommandRes>
{
    public string Language { get; set; } = string.Empty;

    /// <summary>تعداد ماه‌هایی که در نمودار روند رزرو نمایش داده می‌شود.</summary>
    public int MonthsBack { get; set; } = 12;

    public int RecentBookingCount { get; set; } = 6;
}

public sealed class GetAdminDashboardCommandRes : ServiceResContextBase
{
    public DashboardCounters Counters { get; set; } = new();
    public TourBookingSummary Bookings { get; set; } = new();
    public List<TourBookingItemRes> RecentBookings { get; set; } = new();
    public List<DashboardContactItem> RecentMessages { get; set; } = new();
}

public sealed class DashboardCounters
{
    public int Tours { get; set; }
    public int Hotels { get; set; }
    public int Blogs { get; set; }
    public int Visas { get; set; }
    public int Faqs { get; set; }
    public int Bookings { get; set; }
    public int Subscribers { get; set; }
    public int Messages { get; set; }

    /// <summary>تعداد کاربران از لایه‌ی Identity در کنترلر پر می‌شود.</summary>
    public int Travelers { get; set; }
}

public sealed class DashboardContactItem
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
