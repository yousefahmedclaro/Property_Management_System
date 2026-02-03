using Claro.Application.Common.Extensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.Renter;

namespace PropertyCrm.Application.Queries.Renter
{
    public class RenterGetLookupListQuery : IRequest<List<RenterShortVm>>
    {
        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<RenterGetLookupListQuery, List<RenterShortVm>>
        {
            public async Task<List<RenterShortVm>> Handle(RenterGetLookupListQuery request, CancellationToken ct)
            {
                return await context.Renter
                    .AsNoTracking()
                    .ProjectTo<RenterShortVm, PropertyCrm.Domain.Entities.Renter>()
                    .ToListAsync(ct);
            }
        }
    }
}
