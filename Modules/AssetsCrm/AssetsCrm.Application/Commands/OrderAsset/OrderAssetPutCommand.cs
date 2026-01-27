using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.OrderAsset
{
    public class OrderAssetPutCommand : OrderAssetPostPutCommand, IRequest<string>
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<OrderAssetPutCommand, string>
        {
            public async Task<string> Handle(OrderAssetPutCommand request, CancellationToken cancellationToken)
            {
                var existingOrder = await context.AssetsOrders
                .Include(x => x.Asset)
                .Include(x => x.AssetProject)
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (existingOrder is null)
                {
                    throw new NotFoundException("order not found");
                }

                existingOrder.Id = request.Id;

                existingOrder.Asset.CompanyId = request.CompanyId;

                existingOrder.AssetProject.Requirements = request.requirements;

                existingOrder.AssetProject.Notes = request.notes;

                existingOrder.AssetProject.RequestSource = request.requestSource;

                await context.SaveChangesAsync(cancellationToken);

                return existingOrder.Id.ToString();
            }
        }
    }
}
