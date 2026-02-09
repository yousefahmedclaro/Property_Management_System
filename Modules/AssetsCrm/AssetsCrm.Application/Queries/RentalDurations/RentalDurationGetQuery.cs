using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.RentalDurations;

namespace PropertyCrm.Application.Queries.RentalDurations
{
    public class RentalDurationGetQuery : IRequest<RentalDurationVm>
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<RentalDurationGetQuery, RentalDurationVm>
        {
            public async Task<RentalDurationVm> Handle(RentalDurationGetQuery request, CancellationToken cancellationToken)
            {
                var rentalDuration = await context.RentalDuration
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (rentalDuration is null)
                {
                    throw new NotFoundException("Rental duration not found");
                }

                return RentalDurationVm.Create(rentalDuration);
            }
        }
    }
}
