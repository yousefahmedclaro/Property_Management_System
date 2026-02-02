using PropertyCrm.Application;
using PropertyCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.Contract;

namespace PropertyCrm.Application.Queries.Contract
{
    public class ContractGetPageQuery : PagingOptionsRequest, IRequest<PaginatedList<ContractVm>>
    {
        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<ContractGetPageQuery, PaginatedList<ContractVm>>
        {
            public async Task<PaginatedList<ContractVm>> Handle(ContractGetPageQuery request, CancellationToken ct)

                => await context.Contracts
                .Include(x => x.Property)
                .Include(x => x.Owner)
                .Include(x => x.Renter)
                .AsNoTracking()
                .ToPaginatedListAsync(request, ct)
                .ProjectTo<ContractVm, Contracts>();
        }
    }
}
