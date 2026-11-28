using Celestial.Agency.Core.Enum.Booking;

namespace Celestial.Agency.Core.DAL.Repositories.Booking.Model;

/// <summary>خلاصه‌ی آماری رزروها برای داشبورد مدیریت.</summary>
public sealed class TourBookingSummary
{
    public int TotalBookings { get; set; }
    public int TotalPassengers { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal ConfirmedRevenue { get; set; }
    public List<TourBookingStatusCount> StatusCounts { get; set; } = new();
    public List<TourBookingMonthlyPoint> MonthlyTrend { get; set; } = new();
}

public sealed class TourBookingStatusCount
{
    public BookingStatus BookingStatus { get; set; }
    public int Count { get; set; }
}

public sealed class TourBookingMonthlyPoint
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int Count { get; set; }
    public decimal Revenue { get; set; }
}

public sealed class GetTourBookingListReq
{
    public List<BookingStatus> BookingStatus { get; set; } = new();
    public long? TourId { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string BookingCode { get; set; } = string.Empty;
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
