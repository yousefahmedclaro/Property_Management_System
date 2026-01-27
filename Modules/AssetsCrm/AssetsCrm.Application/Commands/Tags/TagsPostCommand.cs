using AssetsCrm.Domain.Entities;
using MediatR;

namespace AssetsCrm.Application.Commands.Tags
{
    public class TagsPostCommand : TagsPostPutCommand, IRequest<string>
    {
        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<TagsPostCommand, string>
        {
            public async Task<string> Handle(TagsPostCommand request, CancellationToken cancellationToken)
            {
                var Tag = new Tag()
                {
                    Name = request.Name.ToLocalizedString(),
                    Category = request.Category
                };

                context.Tags.Add(Tag);

                await context.SaveChangesAsync(cancellationToken);

                return Tag.Id.ToString();
            }
        }
    }
}
