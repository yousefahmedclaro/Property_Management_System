using AssetsCrm.Application.Models.Assets;
using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.Assets
{
    public class AssetsGetListQuery : IRequest<List<CompanyGroup>>
    {
        public class Handler(
            IPropertyCrmDbContext context,
            ICurrentUserService userService)
            : IRequestHandler<AssetsGetListQuery, List<CompanyGroup>>
        {
            public Task<List<CompanyGroup>> Handle(
                AssetsGetListQuery request,
                CancellationToken cancellationToken)
                => context.Companies
                    .Include(c => c.Projects)
                    .ThenInclude(c => c.Assets)
                    .AsNoTracking()
                    .WhereIf(!userService.IsAdmin,
                        c => userService.CompaniesIds.Contains(c.Id))
                    .ProjectTo<CompanyGroup, Company>()
                    .ToListAsync(cancellationToken);
        }
    }
}
