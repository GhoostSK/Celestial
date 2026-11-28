using Celestial.SharedKernel.Domain;
using MediatR;

namespace Celestial.Agency.Service.Command.Comment;

public sealed class ConfirmCommentCommandReq : IRequest<ConfirmCommentCommandRes>
{
    public long EntityId { get; set; }
}

public sealed class ConfirmCommentCommandRes : ServiceResContextBase
{
}
/// <summary>رد کردن نظر در پنل مدیریت (حذف نرم).</summary>
public sealed class RemoveCommentCommandReq : IRequest<RemoveCommentCommandRes>
{
    public long Id { get; set; }
}

public sealed class RemoveCommentCommandRes : ServiceResContextBase
{
}
