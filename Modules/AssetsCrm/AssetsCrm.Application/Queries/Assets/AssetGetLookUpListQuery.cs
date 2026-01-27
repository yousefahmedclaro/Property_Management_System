using AssetsCrm.Application.Models.Assets;
using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.Assets
{
    public class AssetGetLookUpListQuery : IRequest<List<AssetLookupVM>>
    {
        public class Handler(IPropertyCrmDbContext context, ICurrentUserService userService) : IRequestHandler<AssetGetLookUpListQuery, List<AssetLookupVM>>
        {
            public async Task<List<AssetLookupVM>> Handle(AssetGetLookUpListQuery request, CancellationToken cancellationToken)
            {
                return await context.Assets.AsNoTracking()
                    .ProjectTo<AssetLookupVM, Asset>()
                    .ToListAsync();
            }
        }
    }
}
