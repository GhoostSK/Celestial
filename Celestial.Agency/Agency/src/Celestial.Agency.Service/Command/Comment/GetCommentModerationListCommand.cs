using Celestial.Agency.Core.DAL.Model.Global;
using Celestial.SharedKernel.Domain;
using MediatR;

namespace Celestial.Agency.Service.Command.Comment;

/// <summary>فهرست نظرها برای صفحه‌ی بازبینی در پنل مدیریت.</summary>
public sealed class GetCommentModerationListCommandReq : IRequest<GetCommentModerationListCommandRes>
{
    public string Language { get; set; } = "fa";
    public bool? IsConfirmed { get; set; }
    public CommentKeyGroupType? KeyGroup { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public sealed class GetCommentModerationListCommandRes : ServiceResContextBase
{
    public List<CommentModerationItem> Items { get; set; } = new();
    public int TotalRecord { get; set; }
    public int PendingCount { get; set; }
    public PaginationMeta Pagination { get; set; } = new();
}

public sealed class CommentModerationItem
{
    public long Id { get; set; }
    public CommentKeyGroupType KeyGroup { get; set; }
    public long EntityId { get; set; }

    /// <summary>عنوان موجودیتی که نظر روی آن ثبت شده (تور، هتل یا مقاله).</summary>
    public string EntityTitle { get; set; } = string.Empty;

    public string EntitySlug { get; set; } = string.Empty;
    public string CommentText { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;

    /// <summary>نام نمایشی کاربر؛ در کنترلر از Identity پر می‌شود.</summary>
    public string UserName { get; set; } = string.Empty;

    public bool IsConfirmed { get; set; }
    public long? ParentCommentId { get; set; }
    public DateTimeOffset RegisteredAt { get; set; }
}
