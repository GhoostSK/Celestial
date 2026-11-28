using Celestial.Agency.Core.DAL.Model.Global;
using Celestial.Agency.Core.DAL.Repositories.Comment;
using Celestial.Agency.Core.DAL.Repositories.Global;
using Celestial.Agency.Service.Command.Comment;
using MediatR;

namespace Celestial.Agency.Service.CommandHandler.Comment;

/// <summary>
///     نظرها را برای بازبینی برمی‌گرداند و عنوان/اسلاگ موجودیت مربوطه را هم
///     از جدول ترجمه‌ها به آن‌ها می‌چسباند تا پنل مدیریت متن معناداری نشان دهد.
/// </summary>
public sealed class GetCommentModerationListCommandHandler(
    ICommentService commentService,
    ILocalizedPropertyService localizedPropertyService)
    : IRequestHandler<GetCommentModerationListCommandReq, GetCommentModerationListCommandRes>
{
    public async Task<GetCommentModerationListCommandRes> Handle(GetCommentModerationListCommandReq request,
        CancellationToken cancellationToken)
    {
        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize is < 1 or > 100 ? 20 : request.PageSize;

        var data = await commentService.GetCommentModerationList(new GetCommentModerationListReq
        {
            IsConfirmed = request.IsConfirmed,
            KeyGroup = request.KeyGroup,
            PageNumber = pageNumber,
            PageSize = pageSize
        }, cancellationToken);

        var items = data.Items.Select(c => new CommentModerationItem
        {
            Id = c.Id,
            KeyGroup = c.KeyGroup,
            EntityId = c.EntityId,
            CommentText = c.CommentText,
            UserId = c.UserId,
            IsConfirmed = c.IsConfirmed,
            ParentCommentId = c.ParentCommentId,
            RegisteredAt = c.RegisteredAt
        }).ToList();

        await FillEntityTitles(items, request.Language, cancellationToken);

        var totalPages = (int)Math.Ceiling(data.TotalRecord / (double)pageSize);

        return new GetCommentModerationListCommandRes
        {
            Items = items,
            TotalRecord = data.TotalRecord,
            PendingCount = data.PendingCount,
            Pagination = new PaginationMeta
            {
                TotalRecords = data.TotalRecord,
                CurrentPage = pageNumber,
                TotalPages = totalPages,
                NextPage = pageNumber < totalPages ? pageNumber + 1 : null,
                PrevPage = pageNumber > 1 ? pageNumber - 1 : null
            }
        };
    }

    /// <summary>عنوان و اسلاگ هر موجودیت را با یک کوئری برای همه‌ی ردیف‌ها می‌خواند.</summary>
    private async Task FillEntityTitles(List<CommentModerationItem> items, string language,
        CancellationToken cancellationToken)
    {
        if (items.Count == 0) return;

        var entityIds = items.Select(i => i.EntityId).Distinct().ToList();
        var groups = items.Select(i => MapGroup(i.KeyGroup)).Distinct().ToList();

        var properties = await localizedPropertyService.FindAsync(
            p => entityIds.Contains(p.EntityId)
                 && groups.Contains(p.LocalKeyGroup)
                 && p.Language == language
                 && (p.LocalKey == "Title" || p.LocalKey == "Name" || p.LocalKey == "Slug"),
            p => new { p.EntityId, p.LocalKeyGroup, p.LocalKey, p.LocalValue },
            cancellationToken);

        foreach (var item in items)
        {
            var group = MapGroup(item.KeyGroup);
            var own = properties.Where(p => p.EntityId == item.EntityId && p.LocalKeyGroup == group).ToList();

            item.EntityTitle = own.FirstOrDefault(p => p.LocalKey == "Title")?.LocalValue
                               ?? own.FirstOrDefault(p => p.LocalKey == "Name")?.LocalValue
                               ?? string.Empty;
            item.EntitySlug = own.FirstOrDefault(p => p.LocalKey == "Slug")?.LocalValue ?? string.Empty;
        }
    }

    private static LocalKeyGroupType MapGroup(CommentKeyGroupType keyGroup)
    {
        return keyGroup switch
        {
            CommentKeyGroupType.Blog => LocalKeyGroupType.Blog,
            CommentKeyGroupType.Hotel => LocalKeyGroupType.Hotel,
            _ => LocalKeyGroupType.Tour
        };
    }
}
