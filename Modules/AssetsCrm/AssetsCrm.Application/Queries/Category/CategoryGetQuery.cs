using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Application.Models.Category;

namespace PropertyCrm.Application.Queries.Category
{
    public class CategoryGetQuery : IRequest<CategoryVm>
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<CategoryGetQuery, CategoryVm>
        {
            public async Task<CategoryVm> Handle(CategoryGetQuery request, CancellationToken cancellationToken)
            {
                var category = await context.Category
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (category is null)
                {
                    throw new NotFoundException("Category not found");
                }

                return CategoryVm.Create(category);
            }
        }
    }
}
