using Claro.Application.Common.Extensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.RentalDurations;
using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Application.Queries.RentalDurations
{
    public class RentalDurationGetLookupListQuery : IRequest<List<RentalDurationShortVm>>
    {
        public class Handler(IPropertyCrmDbContext context)
            : IRequestHandler<RentalDurationGetLookupListQuery, List<RentalDurationShortVm>>
        {
            public async Task<List<RentalDurationShortVm>> Handle(RentalDurationGetLookupListQuery request, CancellationToken ct)
            {
                return await context.RentalDuration
                    .AsNoTracking()
                    .ProjectTo<RentalDurationShortVm, RentalDuration>()
                    .ToListAsync(ct);
            }
        }
    }
}
