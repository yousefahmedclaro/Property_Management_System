using PropertyCrm.Application;
using PropertyCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.Owners;

namespace PropertyCrm.Application.Queries.Owners
{
    public class OwnersGetPageQuery: PagingOptionsRequest, IRequest<PaginatedList<OwnerVm>>
    {
        public class Handler(IPropertyCrmDbContext context)
            : IRequestHandler<OwnersGetPageQuery, PaginatedList<OwnerVm>>
        {
            public async Task<PaginatedList<OwnerVm>> Handle(OwnersGetPageQuery request, CancellationToken ct)
                => await context.Owner
                .AsNoTracking()
                .ToPaginatedListAsync(request, ct)
                .ProjectTo<OwnerVm, Owner>();
        }
    }
}
