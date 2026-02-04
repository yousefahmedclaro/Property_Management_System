using Claro.Application.Common.Extensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.Category;

namespace PropertyCrm.Application.Queries.Category
{
    public class CategoryGetLookupListQuery : IRequest<List<CategoryShortVm>>
    {
        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<CategoryGetLookupListQuery, List<CategoryShortVm>>
        {
            public async Task<List<CategoryShortVm>> Handle(CategoryGetLookupListQuery request, CancellationToken ct)
            {
                return await context.Category
                    .AsNoTracking()
                    .ProjectTo<CategoryShortVm, Domain.Entities.Category>()
                    .ToListAsync(ct);
            }
        }
    }
}
