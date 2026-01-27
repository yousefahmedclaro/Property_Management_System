using AssetsCrm.Application.Models.Tags;
using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Queries.Tags
{
    public class TagsGetPageQuery : PagingOptionsRequest, IRequest<PaginatedList<TagDto>>
    {
        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<TagsGetPageQuery, PaginatedList<TagDto>>
        {
            public async Task<PaginatedList<TagDto>> Handle(TagsGetPageQuery request, CancellationToken cancellationToken)
            {
                return await context.Tags
                    .AsNoTracking()
                    .ToPaginatedListAsync(request)
                    .ProjectTo<TagDto, Tag>();
            }
        }
    }
}
