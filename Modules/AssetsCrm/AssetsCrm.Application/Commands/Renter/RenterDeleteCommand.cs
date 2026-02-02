using PropertyCrm.Application;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace PropertyCrm.Application.Commands.Buyer
{
    public class RenterDeleteCommand : IRequest<string>
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<RenterDeleteCommand, string>
        {
            public async Task<string> Handle(RenterDeleteCommand request, CancellationToken cancellationToken)
            {
                var renter = await context.Renter.FirstOrDefaultAsync(x => x.Id == request.Id);

                if (renter is null)
                {
                    throw new KeyNotFoundException("Renter not found.");
                }

                context.VRemove(renter);

                await context.SaveChangesAsync(cancellationToken);

                return renter.Id.ToString();
            }
        }
    }
}
