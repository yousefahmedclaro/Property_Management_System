using AssetsCrm.Application.Models.Projects;
using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.Projects
{
    public class AssetProjectGetLookUpListQuery : IRequest<List<AssetProjectShortVm>>
    {
        public class Handler(IPropertyCrmDbContext context, ICurrentUserService userService)
            : IRequestHandler<AssetProjectGetLookUpListQuery, List<AssetProjectShortVm>>
        {
            public Task<List<AssetProjectShortVm>> Handle(
                AssetProjectGetLookUpListQuery request,
                CancellationToken cancellationToken)
                => context.Orders
                    .AsNoTracking()
                    .WhereIf(!userService.IsAdmin,
                        c => userService.CompaniesIds.Contains(c.CompanyId))
                    .ProjectTo<AssetProjectShortVm, AssetProject>()
                    .ToListAsync(cancellationToken);
        }
    }
}
