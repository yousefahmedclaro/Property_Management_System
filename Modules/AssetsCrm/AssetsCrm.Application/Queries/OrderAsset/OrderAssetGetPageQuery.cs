using AssetsCrm.Application.Models.OrderAsset;
using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.OrderAsset
{
    public class OrderAssetGetPageQuery : PagingOptionsRequest, IRequest<PaginatedList<OrderAssetVm>>
    {
        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<OrderAssetGetPageQuery, PaginatedList<OrderAssetVm>>
        {
            public async Task<PaginatedList<OrderAssetVm>> Handle(OrderAssetGetPageQuery request, CancellationToken ct)
            {
                return await context.AssetsOrders
                    .Include(x => x.Asset)
                    .ThenInclude(x => x.Company)
                    .Include(x => x.AssetProject)
                    .AsNoTracking()
                    .ToPaginatedListAsync(request, ct)
                    .ProjectTo<OrderAssetVm, OrderAssets>();
            }
        }
    }
}
