using AssetsCrm.Application.Models.Locations;
using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.Locations
{
    public class AssetLocationGetLookUpListQuery : IRequest<List<AssetLocationShortVm>>
    {
        public class Handler(IPropertyCrmDbContext context)
            : IRequestHandler<AssetLocationGetLookUpListQuery, List<AssetLocationShortVm>>
        {
            public Task<List<AssetLocationShortVm>> Handle(
                AssetLocationGetLookUpListQuery request,
                CancellationToken cancellationToken)
                => context.Locations
                    .Include(c => c.Assets)
                    .AsNoTracking()
                    .ProjectTo<AssetLocationShortVm, AssetLocation>()
                    .ToListAsync(cancellationToken);
        }
    }
}
