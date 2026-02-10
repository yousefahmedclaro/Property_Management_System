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
                .Include(x => x.RentalDuration)
                .Include(x => x.Property)
                .ThenInclude(x => x.Location)
                .Include(x => x.Property)
                .ThenInclude(x => x.Category)
                .Include(x => x.Owner)
                .Include(x => x.Renter)
                .Where(x => x.Property.Deleted == false)
                .AsNoTracking()
                .ToPaginatedListAsync(request, ct)
                .ProjectTo<ContractVm, Contracts>();
        }
    }
}
