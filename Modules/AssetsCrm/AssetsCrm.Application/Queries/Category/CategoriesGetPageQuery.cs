using Claro.Application.Common.Extensions;
using Claro.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.Category;

namespace PropertyCrm.Application.Queries.Category
{
    public class CategoriesGetPageQuery : PagingOptionsRequest, IRequest<PaginatedList<CategoryVm>>
    {
        public class Handler(IPropertyCrmDbContext context)
            : IRequestHandler<CategoriesGetPageQuery, PaginatedList<CategoryVm>>
        {
            public async Task<PaginatedList<CategoryVm>> Handle(CategoriesGetPageQuery request, CancellationToken ct)
                => await context.Category
                    .AsNoTracking()
                    .ToPaginatedListAsync(request, ct)
                    .ProjectTo<CategoryVm, Domain.Entities.Category>();
        }
    }
}
