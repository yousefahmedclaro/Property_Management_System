using Claro.Application.Common.Extensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.Owners;
using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Application.Queries.Owners
{
    public class OwnerGetLookupListQuery : IRequest<List<OwnerShortVm>>
    {
        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<OwnerGetLookupListQuery, List<OwnerShortVm>>
        {
            public async Task<List<OwnerShortVm>> Handle(OwnerGetLookupListQuery request, CancellationToken ct)
            {
                return await context.Owner
                    .AsNoTracking()
                    .ProjectTo<OwnerShortVm, Owner>()
                    .ToListAsync(ct);
            }
        }
    }
}
