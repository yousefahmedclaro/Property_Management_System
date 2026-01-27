using MediatR;

namespace AssetsCrm.Application.Commands.Tags
{
    public class TagsPutCommand : TagsPostPutCommand, IRequest<string>
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<TagsPutCommand, string>
        {
            public async Task<string> Handle(TagsPutCommand request, CancellationToken cancellationToken)
            {
                var tag = context.Tags.FirstOrDefault(c => c.Id == request.Id);

                if (tag is null)
                {
                    throw new Exception("Tag not found");
                }

                tag.Name = request.Name.ToLocalizedString();

                tag.Category = request.Category;

                await context.SaveChangesAsync(cancellationToken);

                return tag.Id.ToString();
            }
        }
    }
}
