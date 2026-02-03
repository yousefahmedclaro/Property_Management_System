using Claro.Application.Common.Extensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.Locations;

namespace PropertyCrm.Application.Queries.Location
{
    public class LocationGetLookupListQuery : IRequest<List<LocationShortVm>>
    {
        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<LocationGetLookupListQuery, List<LocationShortVm>>
        {
            public async Task<List<LocationShortVm>> Handle(LocationGetLookupListQuery request, CancellationToken ct)
            {
                return await context.Location
                    .AsNoTracking()
                    .ProjectTo<LocationShortVm, PropertyCrm.Domain.Entities.Location>()
                    .ToListAsync(ct);
            }
        }
    }
}
