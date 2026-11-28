using Celestial.Agency.Core.DAL.Model.Global;
using Celestial.Agency.Core.DAL.Repositories.Comment;
using Celestial.Agency.DAL.EF.Context.DatabaseContext;
using Celestial.Dal.Ef.SqlServer.Base;
using Microsoft.EntityFrameworkCore;

namespace Celestial.Agency.DAL.EF.Context.Repositories.Comment;

public sealed class CommentRepository(MainDbContext dbContext)
    : RepositoryBase<Core.DAL.Model.Global.Comment>(dbContext), ICommentService
{
    public async Task<List<Core.DAL.Model.Global.Comment>> GetCommentsByEntityAsync(CommentKeyGroupType keyGroup, long entityId,
        CancellationToken cancellationToken)
    {
        return await TableNoTracking
            .IgnoreQueryFilters()
            .Include(x => x.Replies)
            .Where(x => x.KeyGroup == keyGroup && x.EntityId == entityId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Core.DAL.Model.Global.Comment?> GetCommentByIdAsync(long id, CancellationToken cancellationToken)
    {
        return await TableNoTracking
            .IgnoreQueryFilters()
            .Include(x => x.Replies)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
    }

    public async Task<GetCommentModerationListRes> GetCommentModerationList(GetCommentModerationListReq request,
        CancellationToken cancellationToken)
    {
        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize is < 1 or > 100 ? 20 : request.PageSize;

        // نظرهای حذف‌شده در بازبینی نمایش داده نمی‌شوند، اما تأییدنشده‌ها باید دیده شوند
        var query = TableNoTracking.IgnoreQueryFilters().Where(x => !x.IsDeleted);

        if (request.KeyGroup.HasValue)
            query = query.Where(x => x.KeyGroup == request.KeyGroup.Value);

        var pendingCount = await query.CountAsync(x => !x.IsConfirmed, cancellationToken);

        if (request.IsConfirmed.HasValue)
            query = query.Where(x => x.IsConfirmed == request.IsConfirmed.Value);

        var totalRecord = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.RegisteredAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new GetCommentModerationListRes
        {
            Items = items,
            TotalRecord = totalRecord,
            PendingCount = pendingCount
        };
    }
}