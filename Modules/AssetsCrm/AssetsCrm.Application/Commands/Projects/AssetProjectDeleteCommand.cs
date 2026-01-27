using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.Projects
{
    public class AssetProjectDeleteCommand : IRequest
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<AssetProjectDeleteCommand>
        {
            public async Task Handle(AssetProjectDeleteCommand request, CancellationToken cancellationToken)
            {
                var project = await context.Orders
                    .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (project is null)
                {
                    throw new NotFoundException();
                }

                var hasAsset = await context.Assets.AnyAsync(c => c.ProjectId == request.Id, cancellationToken);

                if (hasAsset)
                {
                    throw new BadRequestException("You can not remove this project dou to related assets");
                }

                context.Orders.Remove(project);

                await context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
