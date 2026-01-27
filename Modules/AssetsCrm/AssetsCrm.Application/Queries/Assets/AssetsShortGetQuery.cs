using AssetsCrm.Application.Models.Assets;
using Claro.Application.Common.Exceptions;
using Claro.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.Assets
{
    public class AssetsShortGetQuery : IRequest<AssetVm>
    {
        public Guid Id { get; set; }

        public class Handler(
            IPropertyCrmDbContext context,
            IStorageLocationService locationService,
            ICurrentUserService userService)
            : IRequestHandler<AssetsShortGetQuery, AssetVm>
        {
            public async Task<AssetVm> Handle(AssetsShortGetQuery request, CancellationToken cancellationToken)
            {
                var asset = await context.Assets
                    .Include(c => c.Project)
                    .Include(c => c.Location)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (asset is null ||
                    (!userService.IsAdmin && !userService.CompaniesIds.Contains(asset.Project.CompanyId)))
                {
                    throw new NotFoundException();
                }

                return AssetVm.Create(asset, locationService);
            }
        }
    }
}
