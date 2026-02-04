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
                var contracts = await context.Contracts
                .Include(x => x.Property)
                .Include(x => x.Owner)
                .Include(x => x.Renter)
                .AsNoTracking()
                .Where(x => x.PropertyId == request.PropertyId)
                .ToListAsync();

                return contracts.Select(x => PropertyContractsVm.Create(x, context)).ToList();

            }
        }
    }
}
