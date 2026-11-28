using Celestial.Agency.Core.DAL.Model.Global;

namespace Celestial.Agency.Core.DAL.Repositories.Comment;

/// <summary>پارامترهای فهرست نظرها در پنل مدیریت (برای بازبینی و تأیید).</summary>
public sealed class GetCommentModerationListReq
{
    /// <summary>فقط تأییدشده‌ها، فقط در انتظار، یا هر دو در صورت null.</summary>
    public bool? IsConfirmed { get; set; }

    public CommentKeyGroupType? KeyGroup { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public sealed class GetCommentModerationListRes
{
    public List<Model.Global.Comment> Items { get; set; } = new();
    public int TotalRecord { get; set; }
    public int PendingCount { get; set; }
}
