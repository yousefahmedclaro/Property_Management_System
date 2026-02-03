using Claro.Application.Common.Extensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.Property;

namespace PropertyCrm.Application.Queries.Property
{
    public class PropertyGetLookupListQuery : IRequest<List<PropertyShortVm>>
    {
        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<PropertyGetLookupListQuery, List<PropertyShortVm>>
        {
            public async Task<List<PropertyShortVm>> Handle(PropertyGetLookupListQuery request, CancellationToken ct)
            {
                return await context.Property
                    .AsNoTracking()
                    .ProjectTo<PropertyShortVm, PropertyCrm.Domain.Entities.Property>()
                    .ToListAsync(ct);
            }
        }
    }
}
