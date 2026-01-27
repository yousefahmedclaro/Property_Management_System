using AssetsCrm.Domain.JsonObjects;
using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.Assets
{
    public class AssetsPutCommand : AssetsPostPutCommon, IRequest
    {
        public Guid Id { get; set; }

        public class Validator(IPropertyCrmDbContext context) : CommonValidator<AssetsPutCommand>(context);

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<AssetsPutCommand>
        {
            public async Task Handle(AssetsPutCommand request, CancellationToken cancellationToken)
            {
                var asset = await context.Assets.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (asset is null)
                {
                    throw new NotFoundException();
                }

                asset.Name = request.Name.ToLocalizedString();
                asset.Description = request.Description.ToLocalizedString();
                asset.PointOnMap = request.PointOnMap;
                asset.LocationId = request.LocationId;
                asset.ProjectId = request.ProjectId;
                asset.CompanyId= request.CompanyId;

                asset.Images.RemoveAll(c => true);

                asset.Images.AddRange(request.Images.Select(url => new AssetImage { Url = url }));

                await context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
