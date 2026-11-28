using Celestial.Agency.Core.DAL.Repositories.Comment;
using Celestial.Agency.Service.Command.Comment;
using Celestial.SharedKernel.Common;
using MediatR;

namespace Celestial.Agency.Service.CommandHandler.Comment;

public sealed class RemoveCommentCommandHandler(ICommentService commentService)
    : IRequestHandler<RemoveCommentCommandReq, RemoveCommentCommandRes>
{
    public async Task<RemoveCommentCommandRes> Handle(RemoveCommentCommandReq request,
        CancellationToken cancellationToken)
    {
        var data = await commentService.FindByIdAsync(cancellationToken, request.Id);
        if (data == null)
            return new RemoveCommentCommandRes
            {
                Error = ValidationError.UnhandledValidationError("404", "Comment Not Found")
            };

        // حذف نرم تا سابقه‌ی نظر از بین نرود
        data.IsDeleted = true;
        data.IsConfirmed = false;
        await commentService.UnitOfWork.SaveChangesAsync(cancellationToken);

        return new RemoveCommentCommandRes();
    }
}
