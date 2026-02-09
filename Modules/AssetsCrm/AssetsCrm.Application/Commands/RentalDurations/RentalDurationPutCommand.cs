using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace PropertyCrm.Application.Commands.RentalDurations
{
    public class RentalDurationPutCommand : RentalDurationPostPutCommand, IRequest<string>
    {
        public Guid Id { get; set; }

        public class Validator(IPropertyCrmDbContext context) : CommonValidator<RentalDurationPutCommand>(context);

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<RentalDurationPutCommand, string>
        {
            public async Task<string> Handle(RentalDurationPutCommand request, CancellationToken cancellationToken)
            {
                var rentalDuration = await context.RentalDuration
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (rentalDuration is null)
                {
                    throw new NotFoundException("Rental duration not found");
                }

                rentalDuration.Name = request.Name;

                rentalDuration.Months = request.Months;

                await context.SaveChangesAsync(cancellationToken);

                return rentalDuration.Id.ToString();
            }
        }
    }
}
