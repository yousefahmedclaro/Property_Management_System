using Claro.Application.Common.Extensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.Locations;

namespace PropertyCrm.Application.Queries.Location
{
    public class LocationGetChildQuery : IRequest<List<LocationShortVm>>
    {
        public Guid parentId { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<LocationGetChildQuery, List<LocationShortVm>>
        {
            public async Task<List<LocationShortVm>> Handle(LocationGetChildQuery request, CancellationToken ct)
            {
                return await context.Location
                    .Where(x => x.ParentLocationId == request.parentId)
                    .AsNoTracking()
                    .ProjectTo<LocationShortVm, PropertyCrm.Domain.Entities.Location>()
                    .ToListAsync(ct);
            }
        }
    }
}
