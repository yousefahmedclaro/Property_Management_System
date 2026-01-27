using AssetsCrm.Application.Models.Locations;
using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.Locations
{
    public class AssetLocationGetListQuery : IRequest<List<AssetLocationVm>>
    {
        public class Handler(IPropertyCrmDbContext context, ICurrentUserService userService)
            : IRequestHandler<AssetLocationGetListQuery, List<AssetLocationVm>>
        {
            public Task<List<AssetLocationVm>> Handle(
                AssetLocationGetListQuery request,
                CancellationToken cancellationToken)
            {
                var location = context.Locations.AsQueryable();

                if (!userService.IsAdmin)
                {
                    location = location.Include(c => c.Assets
                        .Where(asset => userService.CompaniesIds.Contains(asset.Project.CompanyId))).AsQueryable();
                }
                else
                {
                    location = location.Include(c => c.Assets);
                }

                return location
                    .AsNoTracking()
                    .ProjectTo<AssetLocationVm, AssetLocation>()
                    .ToListAsync(cancellationToken);
            }
        }
    }
}
