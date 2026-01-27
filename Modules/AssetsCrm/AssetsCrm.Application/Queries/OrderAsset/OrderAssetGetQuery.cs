using AssetsCrm.Application.Models.OrderAsset;
using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.OrderAsset
{
    public class OrderAssetGetQuery : IRequest<OrderAssetVm>
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<OrderAssetGetQuery, OrderAssetVm>
        {
            public async Task<OrderAssetVm> Handle(OrderAssetGetQuery request, CancellationToken cancellationToken)
            {
                var orderAsset = await context.AssetsOrders
                    .Include(x => x.Asset)
                    .ThenInclude(x => x.Company)
                    .Include(x => x.AssetProject)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(o => o.Id == request.Id, cancellationToken);

                if (orderAsset is null)
                {
                    throw new NotFoundException();
                }

                return OrderAssetVm.Create(orderAsset);
            }
        }
    }
}
