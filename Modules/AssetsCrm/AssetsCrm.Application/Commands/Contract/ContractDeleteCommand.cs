using PropertyCrm.Application;
using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application;

namespace PropertyCrm.Application.Commands.Contract
{
    public class ContractDeleteCommand : IRequest<string>
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<ContractDeleteCommand, string>
        {
            public async Task<string> Handle(ContractDeleteCommand request, CancellationToken cancellationToken)
            {
                var contract = await context.Contracts
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (contract is null)
                {
                    throw new NotFoundException("contract not found");
                }

                //if (contract.EndDate > DateTime.UtcNow)
                //{
                //    throw new InvalidOperationException("Cannot delete an active contract.");
                //}

                contract.Property.IsAvailable = true;

                context.VRemove(contract);

                await context.SaveChangesAsync(cancellationToken);

                return request.Id.ToString();
            }
        }
    }
}
