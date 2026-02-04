using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace PropertyCrm.Application.Commands.Category
{
    public class CategoryDeleteCommand : IRequest<string>
    {
        public Guid Id { get; set; }

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<CategoryDeleteCommand, string>
        {
            public async Task<string> Handle(CategoryDeleteCommand request, CancellationToken cancellationToken)
            {
                var category = await context.Category
                    .Include(c => c.Properties)
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (category is null)
                {
                    throw new NotFoundException("Category not found");
                }

                // Check if category has associated properties
                if (category.Properties?.Any() == true)
                {
                    throw new ValidationException();
                }

                context.VRemove(category);

                await context.SaveChangesAsync(cancellationToken);

                return category.Id.ToString();
            }
        }
    }

}
