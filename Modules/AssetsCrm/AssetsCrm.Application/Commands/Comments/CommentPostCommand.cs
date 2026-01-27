using AssetsCrm.Domain.JsonObjects;
using Claro.Application.Common.Exceptions;
using Claro.Application.Common.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.Comments;

public class CommentPostCommand : IRequest
{
    public Guid AssetId { get; set; }

    public string Text { get; set; }

    public class Validator : AbstractValidator<CommentPostCommand>
    {
        public Validator() => RuleFor(x => x.Text).NotEmpty();
    }

    public class Handler(IPropertyCrmDbContext context, ICurrentUserService userService) : IRequestHandler<CommentPostCommand>
    {
        public async Task Handle(CommentPostCommand request, CancellationToken ct)
        {
            var asset = await context.Assets.FirstOrDefaultAsync(c => c.Id == request.AssetId, ct);

            if (asset is null)
                throw new NotFoundException();

            asset.Comments ??= new List<Comment>();

            asset.Comments.Add(new Comment
            {
                Text = request.Text,
                CreateAt = DateTimeOffset.Now,
                CommentId = Guid.NewGuid(),
                UserName = userService.UserName,
                UserId = userService.Id,
                IsResolve = false,
                UserEmail = userService.Email
            });

            await context.SaveChangesAsync(ct);
        }
    }


}
