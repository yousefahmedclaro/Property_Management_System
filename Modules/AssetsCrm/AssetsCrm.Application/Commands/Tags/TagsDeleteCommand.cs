using MediatR;

namespace AssetsCrm.Application.Commands.Tags
{
    public class TagsDeleteCommand : IRequest<string>
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<TagsDeleteCommand, string>
        {
            public async Task<string> Handle(TagsDeleteCommand request, CancellationToken cancellationToken)
            {
                var tag = context.Tags.FirstOrDefault(t => t.Id == request.Id);

                if (tag == null)
                {
                    throw new KeyNotFoundException($"Tag with Id {request.Id} not found.");
                }

                context.Tags.Remove(tag);

                await context.SaveChangesAsync(cancellationToken);

                return $"Tag with Id {request.Id} has been deleted successfully.";
            }
        }
    }
}
