using AssetsCrm.Domain.Entities;
using MediatR;

namespace AssetsCrm.Application.Commands.Locations
{
    public class AssetLocationPostCommand : AssetLocationPostPutCommon, IRequest<string>
    {
        public class Validator : CommonValidator<AssetLocationPostCommand> { }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<AssetLocationPostCommand, string>
        {
            public async Task<string> Handle(AssetLocationPostCommand request, CancellationToken cancellationToken)
            {
                var location = new AssetLocation
                {
                    Name = request.Name.ToLocalizedString()
                };

                await context.Locations.AddAsync(location, cancellationToken);

                await context.SaveChangesAsync(cancellationToken);

                return location.Id.ToString();
            }
        }
    }
}
