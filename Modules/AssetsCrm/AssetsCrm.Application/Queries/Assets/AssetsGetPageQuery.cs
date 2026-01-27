using AssetsCrm.Application.Models.Assets;
using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using Claro.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.Assets
{
    public class AssetsGetPageQuery : PagingOptionsRequest, IRequest<PaginatedList<AssetDto>>
    {
        public List<Guid> ProjectsIds { get; set; }

        public List<Guid> CompaniesIds { get; set; }

        public class Validator : PagingOptionsValidator<AssetsGetPageQuery> { }

        public class Handler(
            IPropertyCrmDbContext context,
            IStorageLocationService locationService)
            : IRequestHandler<AssetsGetPageQuery, PaginatedList<AssetDto>>
        {
            public async Task<PaginatedList<AssetDto>> Handle(
                AssetsGetPageQuery request,
                CancellationToken cancellationToken)

            => await context.Assets
                .Include(a => a.Location)
                .Include(a => a.Company)
                .AsNoTracking()
                .OrderBy(a => a.Name.Ar)
                .Search(request,
                        c => c.Name.Ar,
                        c => c.Name.En,
                        c => c.Location.Name.Ar,
                        c => c.Location.Name.En,
                        c => c.Project.Name.Ar,
                        c => c.Project.Name.En)
                .ToPaginatedListAsync(request, cancellationToken)
                .ProjectTo<AssetDto, Asset>(locationService);
        }
    }
}
