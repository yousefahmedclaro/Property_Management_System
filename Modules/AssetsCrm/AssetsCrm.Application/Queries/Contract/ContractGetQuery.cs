using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.Contract;

namespace PropertyCrm.Application.Queries.Contract
{
    public class ContractGetQuery : IRequest<ContractVm>
    {
        public Guid Id { get; set; }

        public class Hnadler(IPropertyCrmDbContext context) : IRequestHandler<ContractGetQuery, ContractVm>
        {
            public async Task<ContractVm> Handle(ContractGetQuery request, CancellationToken cancellationToken)
            {
                var contract = await context.Contracts
                    .Include(x => x.RentalDuration)
                    .Include(x => x.Property)
                    .ThenInclude(x => x.Location)
                    .Include(x => x.Property)
                    .ThenInclude(x => x.Category)
                    .Include(x => x.Owner)
                    .Include(x => x.Renter)
                    .Where(x => x.Property.Deleted == false)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == request.Id);

                if (contract is null)
                {
                    throw new NotFoundException("this contract is not exist");
                }

                return ContractVm.Create(contract);
            }
        }
    }
}
