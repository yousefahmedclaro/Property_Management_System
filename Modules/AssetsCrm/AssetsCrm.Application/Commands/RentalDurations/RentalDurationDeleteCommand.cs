using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace PropertyCrm.Application.Commands.RentalDurations
{
    public class RentalDurationDeleteCommand : IRequest<string>
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<RentalDurationDeleteCommand, string>
        {
            public async Task<string> Handle(RentalDurationDeleteCommand request, CancellationToken cancellationToken)
            {
                var rentalDuration = await context.RentalDuration
                    .Include(rd => rd.Contracts)
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (rentalDuration is null)
                {
                    throw new NotFoundException("Rental duration not found");
                }

                if (rentalDuration.Contracts?.Any() == true)
                {
                    throw new ValidationException();
                }

                context.VRemove(rentalDuration);

                await context.SaveChangesAsync(cancellationToken);

                return rentalDuration.Id.ToString();
            }
        }
    }
}
