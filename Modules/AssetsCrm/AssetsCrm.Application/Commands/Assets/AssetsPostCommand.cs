using AssetsCrm.Domain.Entities;
using AssetsCrm.Domain.JsonObjects;
using MediatR;

namespace AssetsCrm.Application.Commands.Assets
{
    public class AssetsPostCommand : AssetsPostPutCommon, IRequest<string>
    {
        public class Validator(IPropertyCrmDbContext context) : CommonValidator<AssetsPostCommand>(context);

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<AssetsPostCommand, string>
        {
            public async Task<string> Handle(AssetsPostCommand request, CancellationToken cancellationToken)
            {
                var asset = new Asset
                {
                    Code        = "", //ToDo fill this
                    Name        = request.Name.ToLocalizedString(),
                    Description = request.Description.ToLocalizedString(),
                    PointOnMap  = request.PointOnMap,
                    CompanyId   = request.CompanyId,
                    LocationId  = request.LocationId,
                    ProjectId   = request.ProjectId,
                    Images = request.Images is null
                        ? new List<AssetImage>()
                        : request.Images.Select(url => new AssetImage { Url = url }).ToList()
                };

                await context.Assets.AddAsync(asset, cancellationToken);

                await context.SaveChangesAsync(cancellationToken);

                return asset.Id.ToString();
            }
        }
    }
}
