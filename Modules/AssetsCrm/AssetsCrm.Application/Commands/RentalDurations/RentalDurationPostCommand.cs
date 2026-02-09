using MediatR;
using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Application.Commands.RentalDurations
{
    public class RentalDurationPostCommand : RentalDurationPostPutCommand, IRequest<string>
    {
        public class Validator(IPropertyCrmDbContext context) : CommonValidator<RentalDurationPostCommand>(context);

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<RentalDurationPostCommand, string>
        {
            public async Task<string> Handle(RentalDurationPostCommand request, CancellationToken cancellationToken)
            {
                var rentalDuration = new RentalDuration
                {
                    Name = request.Name,
                    Months = request.Months,
                };

                context.RentalDuration.Add(rentalDuration);

                await context.SaveChangesAsync(cancellationToken);

                return rentalDuration.Id.ToString();
            }
        }
    }
}
