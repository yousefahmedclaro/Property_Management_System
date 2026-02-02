using PropertyCrm.Application;
using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace PropertyCrm.Application.Commands.Owner
{
    public class OwnerPutCommand : OwnerPostPutCommand, IRequest<string>
    {
        public Guid Id { get; set; }
        public class Handle(IPropertyCrmDbContext context) : IRequestHandler<OwnerPutCommand, string>
        {
            async Task<string> IRequestHandler<OwnerPutCommand, string>.Handle(OwnerPutCommand request, CancellationToken cancellationToken)
            {
                var owner = await context.Owner.FirstOrDefaultAsync(x => x.Id == request.Id);

                if (owner is null)
                {
                    throw new NotFoundException();
                }

                owner.Name = request.Name.ToLocalizedString();

                owner.Email = request.Email;

                owner.Budget = request.Budget;

                owner.PhoneNumber = request.PhoneNumber;

                await context.SaveChangesAsync(cancellationToken);

                return owner.Id.ToString();
            }
        }
    }
}
