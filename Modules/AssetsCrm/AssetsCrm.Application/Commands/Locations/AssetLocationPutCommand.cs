using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.Locations
{
    public class AssetLocationPutCommand : AssetLocationPostPutCommon, IRequest
    {
        public Guid Id { get; set; }

        public class Validator : CommonValidator<AssetLocationPutCommand> { }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<AssetLocationPutCommand>
        {
            public async Task Handle(AssetLocationPutCommand request, CancellationToken cancellationToken)
            {
                var location = await context.Locations.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (location is null)
                {
                    throw new NotFoundException();
                }

                location.Name = request.Name.ToLocalizedString();

                await context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
