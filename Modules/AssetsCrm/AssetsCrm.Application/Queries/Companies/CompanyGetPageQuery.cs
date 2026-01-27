using AssetsCrm.Application.Models.Companies;
using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using Claro.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.Companies
{
    public class CompanyGetPageQuery : PagingOptionsRequest, IRequest<PaginatedList<CompanyDto>>
    {
        public class Validator : PagingOptionsValidator<CompanyGetPageQuery>;

        public class Handler(
            IPropertyCrmDbContext context,
            IStorageLocationService locationService)
            : IRequestHandler<CompanyGetPageQuery, PaginatedList<CompanyDto>>
        {
            public Task<PaginatedList<CompanyDto>> Handle(
                CompanyGetPageQuery request,
                CancellationToken cancellationToken)
                => context.Companies
                    .Include(c => c.Projects)
                    .ThenInclude(c => c.Assets)
                    .AsNoTracking()
                    .Search(request, c => c.Name.Ar, c => c.Name.En)
                    .ToPaginatedListAsync(request, cancellationToken)
                    .ProjectTo<CompanyDto, Company>(locationService);
        }
    }
}
