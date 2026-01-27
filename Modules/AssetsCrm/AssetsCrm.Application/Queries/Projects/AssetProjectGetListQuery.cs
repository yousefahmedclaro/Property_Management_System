using AssetsCrm.Application.Models.Projects;
using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.Projects
{
    public class AssetProjectGetListQuery : IRequest<List<AssetProjectVm>>
    {
        public class Handler(IPropertyCrmDbContext context, ICurrentUserService userService)
            : IRequestHandler<AssetProjectGetListQuery, List<AssetProjectVm>>
        {
            public Task<List<AssetProjectVm>> Handle(
                AssetProjectGetListQuery request,
                CancellationToken cancellationToken)
                => context.Orders
                    .Include(c => c.Assets)
                    .Include(c => c.Company)
                    .AsNoTracking()
                    .WhereIf(!userService.IsAdmin,
                        c => userService.CompaniesIds.Contains(c.CompanyId))
                    .ProjectTo<AssetProjectVm, AssetProject>()
                    .ToListAsync(cancellationToken);
        }
    }
}
