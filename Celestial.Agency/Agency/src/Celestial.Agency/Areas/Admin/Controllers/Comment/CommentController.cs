using Celestial.Agency.Api.Areas.Admin.Models.Dto;
using Celestial.Agency.Api.Identity.Model;
using Celestial.Agency.Core.DAL.Model.Global;
using Celestial.Agency.Service.Command.Comment;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Celestial.Agency.Api.Areas.Admin.Controllers.Comment;

public class CommentController(UserManager<User> userManager) : BaseController
{
    /// <summary>فهرست نظرها برای بازبینی؛ با فیلتر وضعیت تأیید و نوع موجودیت.</summary>
    [HttpGet]
    public async Task<IActionResult> GetCommentList([FromQuery] string? language, [FromQuery] bool? isConfirmed,
        [FromQuery] CommentKeyGroupType? keyGroup, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var response = await Mediator.Send(new GetCommentModerationListCommandReq
        {
            Language = string.IsNullOrWhiteSpace(language) ? "fa" : language,
            IsConfirmed = isConfirmed,
            KeyGroup = keyGroup,
            PageNumber = pageNumber,
            PageSize = pageSize
        }, cancellationToken);

        if (response.HasError) return BadRequest(response.Error);

        // نام نویسنده‌ها فقط در این لایه در دسترس است چون لایه‌ی Service به Identity وصل نیست
        var userIds = response.Items.Select(i => i.UserId).Where(id => !string.IsNullOrWhiteSpace(id)).Distinct()
            .ToList();

        if (userIds.Count > 0)
        {
            var users = await userManager.Users.AsNoTracking()
                .Where(u => userIds.Contains(u.Id))
                .Select(u => new { u.Id, u.UserName, u.Name, u.LastName })
                .ToListAsync(cancellationToken);

            foreach (var item in response.Items)
            {
                var user = users.FirstOrDefault(u => u.Id == item.UserId);
                if (user == null) continue;

                var fullName = $"{user.Name} {user.LastName}".Trim();
                item.UserName = string.IsNullOrWhiteSpace(fullName) ? user.UserName ?? string.Empty : fullName;
            }
        }

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> ConfirmComment(ConfirmCommentReqDto request, CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(request.Adapt<ConfirmCommentCommandReq>(), cancellationToken);
        if (response.HasError) return BadRequest(response.Error);
        return Ok("comment confirmed successfully");
    }

    /// <summary>رد کردن نظر؛ نظر حذف نرم می‌شود و از سایت برداشته می‌شود.</summary>
    [HttpDelete]
    public async Task<IActionResult> RemoveComment([FromQuery] long id, CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(new RemoveCommentCommandReq { Id = id }, cancellationToken);
        if (response.HasError) return BadRequest(response.Error);
        return Ok("comment removed successfully");
    }
}
