using Claro.Application.Common.Extensions;
using Claro.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.Property;

namespace PropertyCrm.Application.Queries.Property
{
    public class PropertyGetPageQuery : PagingOptionsRequest, IRequest<PaginatedList<PropertyVm>>
    {
        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<PropertyGetPageQuery, PaginatedList<PropertyVm>>
        {
            public async Task<PaginatedList<PropertyVm>> Handle(PropertyGetPageQuery request, CancellationToken ct)
             => await context.Property
                .Include(x => x.Owner)
                .Include(x => x.Location)
                .Include(x => x.Category)
                .Include(x => x.AllowedRentalDurations)
                .ThenInclude(x => x.RentalDuration)
                .Where(x => x.IsAvailable)
                .AsNoTracking()
                .ToPaginatedListAsync(request, ct)
                .ProjectTo<PropertyVm, PropertyCrm.Domain.Entities.Property>();   
        }
    }
}
