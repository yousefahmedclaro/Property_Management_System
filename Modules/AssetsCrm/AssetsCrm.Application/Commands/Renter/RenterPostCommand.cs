using PropertyCrm.Application;
using MediatR;
using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Application.Commands.Buyer
{
    public class RenterPostCommand : RenterPostPutCommand, IRequest<string>
    {
        public class Validator(IPropertyCrmDbContext context) : CommonValidator<RenterPostCommand>(context);

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<RenterPostCommand, string>
        {
            public async Task<string> Handle(RenterPostCommand request, CancellationToken cancellationToken)
            {
                var buyer = new Renter
                {
                    Name = request.Name.ToLocalizedString(),
                    Email = request.Email,
                    Budget = request.Budget,
                    PhoneNumber = request.PhoneNumber,
                };

                context.Renter.Add(buyer);

                await context.SaveChangesAsync(cancellationToken);

                return buyer.Id.ToString();
            }
        }
    }
}
