using Celestial.Agency.Api.Identity.Model;
using Celestial.Agency.Service.Command.Dashboard;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Celestial.Agency.Api.Areas.Admin.Controllers.Dashboard;

public class DashboardController(UserManager<User> userManager) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetSummary([FromQuery] string? language, [FromQuery] int monthsBack,
        CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(new GetAdminDashboardCommandReq
        {
            Language = language ?? "fa",
            MonthsBack = monthsBack is > 0 and <= 24 ? monthsBack : 12
        }, cancellationToken);

        if (response.HasError)
            return BadRequest(response.Error);

        // شمار کاربران از Identity می‌آید که لایه‌ی Service به آن دسترسی ندارد
        response.Counters.Travelers = await userManager.Users.CountAsync(cancellationToken);

        return Ok(response);
    }
}
