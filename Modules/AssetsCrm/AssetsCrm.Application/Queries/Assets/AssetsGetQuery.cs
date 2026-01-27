using AssetsCrm.Application.Models.Assets;
using Claro.Application.Common.Exceptions;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.Assets
{
    public class AssetsGetQuery : IRequest<AssetDto>
    {
        public Guid Id { get; set; }

        public class Handler(
            IPropertyCrmDbContext context,
            IStorageLocationService locationService,
            ICurrentUserService userService)
            : IRequestHandler<AssetsGetQuery, AssetDto>
        {
            public async Task<AssetDto> Handle(
                AssetsGetQuery request,
                CancellationToken cancellationToken)
            {

                var asset = await context.Assets
                    .Include(a => a.Company)
                    .Include(a => a.Location)
                    .AsNoTracking()
                    .WhereIf(! userService.IsAdmin, a => userService.CompaniesIds.Contains(a.Company.Id))
                    .FirstOrDefaultAsync(a => a.Id == request.Id);

                if (asset is null)
                {
                    throw new NotFoundException();
                }

                return AssetDto.Create(asset, locationService);
            }
        }
    }
}
