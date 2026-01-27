using AssetsCrm.Application.Models.Projects;
using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using Claro.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.Projects
{
    public class AssetProjectGetPageQuery : PagingOptionsRequest, IRequest<PaginatedList<AssetProjectDto>>
    {
        public List<Guid> CompaniesIds { get; set; }

        public class Validator : PagingOptionsValidator<AssetProjectGetPageQuery> { }

        public class Handler(IPropertyCrmDbContext context, ICurrentUserService currentUser)
            : IRequestHandler<AssetProjectGetPageQuery, PaginatedList<AssetProjectDto>>
        {
            public Task<PaginatedList<AssetProjectDto>> Handle(
                AssetProjectGetPageQuery request,
                CancellationToken cancellationToken)
            {
                Console.WriteLine(currentUser.IsAuthenticated);
                Console.WriteLine(currentUser.IsAdmin);
                     return context.Orders
                    .Include(c => c.Assets)
                    .Include(c => c.Company)
                    .AsNoTracking()
                    //.WhereIf(!currentUser.IsAdmin)
                    .Search(request, c => c.Name.Ar, c => c.Name.En)
                    .ToPaginatedListAsync(request, cancellationToken)
                    .ProjectTo<AssetProjectDto, AssetProject>();

            }

        }
    }
}
