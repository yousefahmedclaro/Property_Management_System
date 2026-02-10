using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.Contract;

namespace PropertyCrm.Application.Queries.Contract
{
    public class PropertyContractsGetListQuery : IRequest<List<PropertyContractsVm>>
    {
        public Guid PropertyId { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<PropertyContractsGetListQuery, List<PropertyContractsVm>>
        {
            public async Task<List<PropertyContractsVm>> Handle(PropertyContractsGetListQuery request, CancellationToken cancellationToken)
            {
                var property = await context.Property
                    .FirstOrDefaultAsync(x => x.Id == request.PropertyId, cancellationToken);

                if (property is null)
                {
                    throw new NotFoundException("this property is deleted");
                }

                var Propertycontracts = await context.Contracts
                    .Include(x => x.RentalDuration)
                    .Include(x => x.Property)
                    .ThenInclude(x => x.Location)
                    .Include(x => x.Property)
                    .ThenInclude(x => x.Category)
                    .Include(x => x.Owner)
                    .Include(x => x.Renter)
                    .Where(x => x.PropertyId == request.PropertyId || property.Deleted == false)
                    .ToListAsync();

                return Propertycontracts.Select(x => PropertyContractsVm.Create(x, context)).ToList();

            }
        }
    }
}
