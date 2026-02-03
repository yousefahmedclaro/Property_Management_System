using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.Locations;

namespace PropertyCrm.Application.Queries.Location
{
    public class LocationGetQuery : IRequest<LocationVm>
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<LocationGetQuery, LocationVm>
        {
            public async Task<LocationVm> Handle(LocationGetQuery request, CancellationToken cancellationToken)
            {
                var location = await context.Location
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (location is null)
                {
                    throw new NotFoundException("Location not found");
                }

                return LocationVm.Create(location);
            }
        }
    }
}
