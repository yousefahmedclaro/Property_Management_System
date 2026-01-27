using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.Locations
{
    public class AssetLocationDeleteCommand : IRequest
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<AssetLocationDeleteCommand>
        {
            public async Task Handle(AssetLocationDeleteCommand request, CancellationToken cancellationToken)
            {
                var location = await context.Locations
                    .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (location is null)
                {
                    throw new NotFoundException();
                }

                var hasAsset = await context.Assets.AnyAsync(c => c.LocationId == request.Id, cancellationToken);

                if (hasAsset)
                {
                    throw new BadRequestException("You can not remove this location dou to related assets");
                }

                context.Locations.Remove(location);

                await context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
