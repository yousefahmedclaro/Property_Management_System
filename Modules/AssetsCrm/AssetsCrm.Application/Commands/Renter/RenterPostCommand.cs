using AssetsCrm.Application;
using MediatR;
using AssetsCrm.Domain.Entities;

namespace PropertyCrm.Application.Commands.Buyer
{
    public class RenterPostCommand : RenterPostPutCommand, IRequest<string>
    {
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
