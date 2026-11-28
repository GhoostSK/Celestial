using Celestial.Agency.Core.DAL.Model.Booking;
using Celestial.Agency.Core.DAL.Repositories.Booking;
using Celestial.Agency.Core.DAL.Repositories.Booking.Model;
using Celestial.Agency.Core.Enum.Booking;
using Celestial.Agency.DAL.EF.Context.DatabaseContext;
using Celestial.Dal.Ef.SqlServer.Base;
using Microsoft.EntityFrameworkCore;

namespace Celestial.Agency.DAL.EF.Context.Repositories.Booking;

public sealed class TourBookingRepository(MainDbContext dbContext)
    : RepositoryBase<TourBooking>(dbContext), ITourBookingService
{
    public async Task<(List<TourBooking> Items, int TotalPages, int TotalRecord)> GetBookingList(
        GetTourBookingListReq model, CancellationToken cancellationToken)
    {
        var query = TableNoTracking.Where(p => !p.IsDeleted);

        if (model.BookingStatus.Any())
            query = query.Where(p => model.BookingStatus.Contains(p.BookingStatus));

        if (model.TourId.HasValue)
            query = query.Where(p => p.TourId == model.TourId.Value);

        if (!string.IsNullOrWhiteSpace(model.PhoneNumber))
            query = query.Where(p => p.PhoneNumber == model.PhoneNumber);

        if (!string.IsNullOrWhiteSpace(model.BookingCode))
            query = query.Where(p => p.BookingCode == model.BookingCode);

        var totalRecord = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalRecord / (double)model.PageSize);

        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((model.PageNumber - 1) * model.PageSize)
            .Take(model.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalPages, totalRecord);
    }

    public async Task<TourBooking?> GetBookingByCode(string bookingCode, CancellationToken cancellationToken)
    {
        return await TableNoTracking
            .FirstOrDefaultAsync(p => p.BookingCode == bookingCode && !p.IsDeleted, cancellationToken);
    }

    public async Task<int> GetReservedSeatCount(long tourId, CancellationToken cancellationToken)
    {
        return await TableNoTracking
            .Where(p => p.TourId == tourId
                        && !p.IsDeleted
                        && p.BookingStatus != BookingStatus.Cancelled
                        && p.BookingStatus != BookingStatus.Rejected)
            .SumAsync(p => p.PassengerCount, cancellationToken);
    }

    public async Task<TourBookingSummary> GetBookingSummary(int monthsBack, CancellationToken cancellationToken)
    {
        var query = TableNoTracking.Where(p => !p.IsDeleted);

        var summary = new TourBookingSummary
        {
            TotalBookings = await query.CountAsync(cancellationToken),
            TotalPassengers = await query.SumAsync(p => (int?)p.PassengerCount, cancellationToken) ?? 0,
            TotalRevenue = await query.SumAsync(p => (decimal?)p.TotalPrice, cancellationToken) ?? 0,
            ConfirmedRevenue = await query
                .Where(p => p.BookingStatus == BookingStatus.Confirmed)
                .SumAsync(p => (decimal?)p.TotalPrice, cancellationToken) ?? 0,
            StatusCounts = await query
                .GroupBy(p => p.BookingStatus)
                .Select(g => new TourBookingStatusCount { BookingStatus = g.Key, Count = g.Count() })
                .ToListAsync(cancellationToken)
        };

        // روند ماهانه: از ابتدای ماهِ «monthsBack - 1» ماه پیش تا امروز
        var firstDay = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc)
            .AddMonths(-(monthsBack - 1));

        var points = await query
            .Where(p => p.CreatedAt >= firstDay)
            .GroupBy(p => new { p.CreatedAt.Year, p.CreatedAt.Month })
            .Select(g => new TourBookingMonthlyPoint
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                Count = g.Count(),
                Revenue = g.Sum(p => p.TotalPrice)
            })
            .ToListAsync(cancellationToken);

        // ماه‌های بدون رزرو هم باید در نمودار صفر نشان داده شوند
        for (var i = 0; i < monthsBack; i++)
        {
            var month = firstDay.AddMonths(i);
            var point = points.FirstOrDefault(p => p.Year == month.Year && p.Month == month.Month)
                        ?? new TourBookingMonthlyPoint { Year = month.Year, Month = month.Month };

            summary.MonthlyTrend.Add(point);
        }

        return summary;
    }

    public async Task<string> GenerateUniqueBookingCodeAsync(CancellationToken cancellationToken)
    {
        string code;
        do
        {
            code = GenerateBookingCode();
        } while (await Table.AnyAsync(p => p.BookingCode == code, cancellationToken));

        return code;
    }

    private static string GenerateBookingCode()
    {
        const string upper = "ABCDEFGHIJKLMNPQRSTUVWXYZ";
        const string digits = "123456789";

        var random = new Random();
        var letters = new string(Enumerable.Range(0, 2).Select(_ => upper[random.Next(upper.Length)]).ToArray());
        var numbers = new string(Enumerable.Range(0, 6).Select(_ => digits[random.Next(digits.Length)]).ToArray());

        return $"CB-{letters}{numbers}";
    }
}
