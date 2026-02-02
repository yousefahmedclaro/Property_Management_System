using PropertyCrm.Application;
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
                    .Include(x => x.Owner)
                    .Include(x => x.Renter)
                    .Include(x => x.Property)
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
