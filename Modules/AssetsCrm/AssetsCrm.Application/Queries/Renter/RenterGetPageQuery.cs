using PropertyCrm.Application;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.Renter;

namespace PropertyCrm.Application.Queries.Renter
{
    public class RenterGetPageQuery : PagingOptionsRequest, IRequest<PaginatedList<RenterVm>>
    {
        public class Handler(IPropertyCrmDbContext context)
            : IRequestHandler<RenterGetPageQuery, PaginatedList<RenterVm>>
        {
            public async Task<PaginatedList<RenterVm>> Handle(RenterGetPageQuery request, CancellationToken ct)
             => await context.Renter
                .AsNoTracking()
                .ToPaginatedListAsync(request, ct)
                .ProjectTo<RenterVm, PropertyCrm.Domain.Entities.Renter>();       
        }
    }
}
