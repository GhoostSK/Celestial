using Celestial.Agency.Core.DAL.Model.Hotel;
using Celestial.Agency.Core.DAL.Model.Tour;
using Celestial.Agency.Core.DAL.Repositories.Booking;
using Celestial.Agency.Core.DAL.Repositories.Contact;
using Celestial.Agency.Core.DAL.Repositories.Faq;
using Celestial.Agency.Core.DAL.Repositories.Hotel;
using Celestial.Agency.Core.DAL.Repositories.Hotel.Model;
using Celestial.Agency.Core.DAL.Repositories.Newsletter;
using Celestial.Agency.Core.DAL.Repositories.Blog;
using Celestial.Agency.Core.DAL.Repositories.Tour;
using Celestial.Agency.Core.DAL.Repositories.Visa;
using Celestial.Agency.Service.Command.Booking;
using Celestial.Agency.Service.Command.Dashboard;
using Celestial.SharedKernel.Mediator;
using Mapster;

namespace Celestial.Agency.Service.CommandHandler.Dashboard;

/// <summary>
///     همه‌ی آمار داشبورد مدیریت را در یک فراخوانی جمع می‌کند تا صفحه‌ی داشبورد
///     مجبور نباشد به چند اندپوینت جداگانه درخواست بزند.
/// </summary>
public sealed class GetAdminDashboardCommandHandler(
    ITourService tourService,
    IHotelService hotelService,
    IBlogService blogService,
    IVisaService visaService,
    IFaqService faqService,
    ITourBookingService bookingService,
    INewsletterSubscriptionService newsletterService,
    IContactUsService contactUsService)
    : BaseRequestHandler<GetAdminDashboardCommandReq, GetAdminDashboardCommandRes>
{
    protected override async Task<GetAdminDashboardCommandRes> HandleCore(GetAdminDashboardCommandReq request,
        CancellationToken cancellationToken)
    {
        // برای شمارش کل، یک صفحه‌ی تک‌ردیفی کافی است؛ عدد کل از خود کوئری می‌آید
        var tours = await tourService.GetToursList(new GetTourListReq { PageNumber = 1, PageSize = 1 },
            cancellationToken);
        var hotels = await hotelService.GetHotelsList(new GetHotelsListReq { PageNumber = 1, PageSize = 1 },
            cancellationToken);
        var blogs = await blogService.GetBlogsList(0, new List<long>(), 1, 1, cancellationToken);
        var newsletter = await newsletterService.GetSubscriptionList(false, 1, 1, cancellationToken);

        var faqs = await faqService.GetFaqList(false, cancellationToken);
        var contacts = await contactUsService.GetContactList(cancellationToken);

        var bookingSummary = await bookingService.GetBookingSummary(request.MonthsBack, cancellationToken);
        var recentBookings = await bookingService.GetBookingList(
            new Core.DAL.Repositories.Booking.Model.GetTourBookingListReq
            {
                PageNumber = 1,
                PageSize = request.RecentBookingCount
            }, cancellationToken);

        return new GetAdminDashboardCommandRes
        {
            Counters = new DashboardCounters
            {
                Tours = tours.totalRecord,
                Hotels = hotels.totalRecord,
                Blogs = blogs.TotalRecord,
                Visas = await visaService.GetVisaCount(cancellationToken),
                Faqs = faqs.Count,
                Bookings = bookingSummary.TotalBookings,
                Subscribers = newsletter.TotalRecord,
                Messages = contacts.Count
            },
            Bookings = bookingSummary,
            RecentBookings = recentBookings.Items.Adapt<List<TourBookingItemRes>>(),
            RecentMessages = contacts
                .OrderByDescending(c => c.CreatedAt)
                .Take(5)
                .Select(c => new DashboardContactItem
                {
                    Id = c.Id,
                    Name = c.Name,
                    Email = c.Email,
                    Message = c.Message,
                    CreatedAt = c.CreatedAt
                })
                .ToList()
        };
    }
}
