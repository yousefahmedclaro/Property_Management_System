using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.OrderAsset
{
    public class OrderAssetDeleteCommand : IRequest<String> 
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<OrderAssetDeleteCommand, string>
        {
            public async Task<string> Handle(OrderAssetDeleteCommand request, CancellationToken cancellationToken)
            {
                var orderAsset = await context.AssetsOrders
                    .IgnoreQueryFilters()
                    .Include(x => x.AssetProject)
                    .Include(x => x.AssetProject.OrderAssets)
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (orderAsset is null)
                {
                    throw new NotFoundException("order assets not found");
                }

                var order = orderAsset.AssetProject;

                if (order is null)
                {
                    throw new NotFoundException("order not found");

                }

                context.AssetsOrders.Remove(orderAsset);

                context.VRemove(order);

                await context.SaveChangesAsync(cancellationToken);

                return $"{orderAsset.Id} Deleted";
            }
        }
    }
}
