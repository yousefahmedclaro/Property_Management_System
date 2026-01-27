using System.Text;
using AssetsCrm.Domain.Entities;
using AssetsCrm.Domain.Enums;
using AssetsCrm.Domain.JsonObjects;
using AssetsCrm.Domain.JsonObjects;
using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.OrderAsset
{
    public class OrderAssetPostCommand : OrderAssetPostPutCommand, IRequest<string>
    {
        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<OrderAssetPostCommand, string>
        {
            public async Task<string> Handle(OrderAssetPostCommand request, CancellationToken cancellationToken)
            {

                var selectedCompany = await context.Companies
                    .FirstOrDefaultAsync(c => c.Id == request.CompanyId);

                if (selectedCompany is null)
                {
                    throw new NotFoundException();
                }

                var assetsIds = request.assetsIds.ToList();

                var selectedAssets = await context.Assets
                    .Where(a => assetsIds.Contains(a.Id))
                    .Select(a => new {a.Id, a.CompanyId})
                    .ToListAsync();

                var invalidAssets = selectedAssets
                    .FirstOrDefault(a => a.CompanyId != request.CompanyId);

                if (invalidAssets is not null)
                {
                    throw new NotFoundException("there is assets without company");
                }

                var order = new AssetProject()
                {
                    Id = Guid.NewGuid(),
                    Name = request.Name,
                    OrderCode = GenerateOrderCode(selectedCompany),
                    CompanyId = request.CompanyId,
                    Notes = request.notes,
                    Requirements = request.requirements,
                    RequestSource = request.requestSource,
                    OrderAssets = new List<OrderAssets>(),

                    Status = new List<OrderStatus>
                    {
                        new OrderStatus
                        {
                           Id = Guid.NewGuid(),
                           Status = Status.NewOrder,
                           Date = DateTime.UtcNow
                        }
                    }
                };

                foreach (var asset in selectedAssets)
                {
                    order.OrderAssets.Add(new OrderAssets
                    {
                        Id = Guid.NewGuid(),
                        AssetId = asset.Id,
                        AssetProjectId = order.Id
                    });
                }

                await context.Orders.AddAsync(order, cancellationToken);

                await context.SaveChangesAsync(cancellationToken);

                return order.Id.ToString();
            }
        }

        public static string GenerateOrderCode(Company selectedCompany)
        {
            StringBuilder Code = new StringBuilder();

            Code.Append("ORD-");

            Code.Append(GenerateRandomNumber());

            Code.Append("--");

            Code.Append(selectedCompany.Name);

            return Code.ToString();

        }
        public static int GenerateRandomNumber()
        {
            var rnd = new Random();

            int randomNumber = rnd.Next(10000,99999);

            return randomNumber;
        }
    }
}
