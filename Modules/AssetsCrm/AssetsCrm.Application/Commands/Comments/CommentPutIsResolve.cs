using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.Comments;

public class CommentPutIsResolve : IRequest
{
    public Guid CommentId { get; set; }

    public Guid AssetId { get; set; }

    public class Handler(IPropertyCrmDbContext context) : IRequestHandler<CommentPutIsResolve>
    {
        public async Task Handle(CommentPutIsResolve request, CancellationToken ct)
        {
            var asset = await context.Assets.FirstOrDefaultAsync(c => c.Id == request.AssetId, ct);

            if (asset is null)
                throw new NotFoundException();

            var comment = asset.Comments.FirstOrDefault(c => c.CommentId == request.CommentId);

            if (comment is null)
                throw new NotFoundException();

            comment.IsResolve = true;

            await context.SaveChangesAsync(ct);
        }
    }
}
