using Claro.Application.Common.Extensions;
using Claro.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.Locations;

namespace PropertyCrm.Application.Queries.Location
{
    public class LocationsGetPageQuery : PagingOptionsRequest, IRequest<PaginatedList<LocationVm>>
    {
        public class Handler(IPropertyCrmDbContext context)
            : IRequestHandler<LocationsGetPageQuery, PaginatedList<LocationVm>>
        {
            public async Task<PaginatedList<LocationVm>> Handle(LocationsGetPageQuery request, CancellationToken ct)
                => await context.Location
                    .Include(x => x.ParentLocation)
                    .AsNoTracking()
                    .ToPaginatedListAsync(request, ct)
                    .ProjectTo<LocationVm, PropertyCrm.Domain.Entities.Location>();
        }
    }
}
