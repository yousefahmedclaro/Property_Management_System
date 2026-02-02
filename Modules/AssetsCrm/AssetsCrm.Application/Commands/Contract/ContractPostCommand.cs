using PropertyCrm.Application;
using PropertyCrm.Domain.Entities;
using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application;

namespace PropertyCrm.Application.Commands.Contract
{
    public class ContractPostCommand : ContractPostPutCommand, IRequest<string>
    {
        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<ContractPostCommand, string>
        {
            public async Task<string> Handle(ContractPostCommand request, CancellationToken cancellationToken)
            {

                var property = await context.Property
                    .FirstOrDefaultAsync(x=> x.Id == request.PropertyId, cancellationToken);

                if (property is null)
                {
                    throw new NotFoundException("property not found");
                }


                var renter = await context.Renter
                    .FirstOrDefaultAsync(x=> x.Id == request.RenterId, cancellationToken);

                if (renter is null)
                {
                    throw new NotFoundException("renter not found");
                }


                var owner =  await context.Owner
                    .FirstOrDefaultAsync(x=> x.Id == request.OwnerId, cancellationToken);

                if (owner is null)
                {
                    throw new NotFoundException("owner not found");
                }


                if (property.IsAvailable || owner.Id == property.OwnerId)
                {
                    var contract = new Contracts()
                    {
                        OwnerId = request.OwnerId,
                        RenterId = request.RenterId,
                        PropertyId = request.PropertyId,
                        StartDate = DateTime.UtcNow,
                        EndDate = request.EndDate,
                        MonthlyRentAmount = request.MonthlyRentAmount,
                    };

                    property.IsAvailable = false;

                    context.Contracts.Add(contract);

                    await context.SaveChangesAsync(cancellationToken);

                    return contract.Id.ToString();
                }
                return null;
            }
        }
    }
}
