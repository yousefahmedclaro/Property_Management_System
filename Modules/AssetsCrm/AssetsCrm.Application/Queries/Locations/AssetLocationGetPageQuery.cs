using AssetsCrm.Application.Models.Locations;
using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.Locations
{
    public class AssetLocationGetPageQuery : PagingOptionsRequest, IRequest<PaginatedList<AssetLocationDto>>
    {
        public class Validator : PagingOptionsValidator<AssetLocationGetPageQuery> { }

        public class Handler(IPropertyCrmDbContext context)
            : IRequestHandler<AssetLocationGetPageQuery, PaginatedList<AssetLocationDto>>
        {
            public Task<PaginatedList<AssetLocationDto>> Handle(
                AssetLocationGetPageQuery request,
                CancellationToken cancellationToken)
                => context.Locations
                    .Include(c => c.Assets)
                    .AsNoTracking()
                    .Search(request, c => c.Name.Ar, c => c.Name.En)
                    .ToPaginatedListAsync(request, cancellationToken)
                    .ProjectTo<AssetLocationDto, AssetLocation>();
        }
    }
}
