using AssetsCrm.Application.Models.Companies;
using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.Companies
{
    public class CompanyGetLookUpListQuery : IRequest<List<CompanyShortVm>>
    {
        public class Handler(IPropertyCrmDbContext context, ICurrentUserService userService)
            : IRequestHandler<CompanyGetLookUpListQuery, List<CompanyShortVm>>
        {
            public Task<List<CompanyShortVm>> Handle(
                CompanyGetLookUpListQuery request,
                CancellationToken cancellationToken)
                => context.Companies
                    .Include(c => c.Projects)
                    .ThenInclude(c => c.Assets)
                    .AsNoTracking()
                    .ProjectTo<CompanyShortVm, Company>()
                    .ToListAsync(cancellationToken);
        }
    }
}
