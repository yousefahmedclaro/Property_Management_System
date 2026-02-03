using PropertyCrm.Application;
using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace PropertyCrm.Application.Commands.Buyer
{
    public class RenterPutCommand : RenterPostPutCommand, IRequest<string>
    {
        public Guid Id { get; set; }

        public class Validator(IPropertyCrmDbContext context) : CommonValidator<RenterPutCommand>(context);

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<RenterPutCommand, string>
        {
            public async Task<string> Handle(RenterPutCommand request, CancellationToken cancellationToken)
            {
                var renter = await context.Renter.FirstOrDefaultAsync(x => x.Id == request.Id);

                if (renter is null)
                {
                    throw new NotFoundException($"Renter with Id {request.Id} not found.");
                }

                renter.Name = request.Name.ToLocalizedString();

                renter.Email = request.Email;

                renter.Budget = request.Budget;

                renter.PhoneNumber = request.PhoneNumber;

                await context.SaveChangesAsync(cancellationToken);

                return renter.Id.ToString();
            }
        }
    }
}
