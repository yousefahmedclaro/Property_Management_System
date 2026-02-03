using MediatR;
using PropertyCrm.Application.Commands.Owner;

namespace PropertyCrm.Application.Commands.Owners
{
    public class OwnerPostCommand : OwnerPostPutCommand, IRequest<string>
    {
        public class Validator(IPropertyCrmDbContext context) : CommonValidator<OwnerPostCommand>(context);
        
        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<OwnerPostCommand, string>
        {
            public async Task<string> Handle(OwnerPostCommand request, CancellationToken cancellationToken)
            {
                var owner = new PropertyCrm.Domain.Entities.Owner
                {
                    Name = request.Name.ToLocalizedString(),
                    Email = request.Email,
                    Budget = 0,
                    PhoneNumber = request.PhoneNumber,
                };

                context.Owner.Add(owner);

                await context.SaveChangesAsync(cancellationToken);

                return owner.Id.ToString();

            }
        }
    }
}
