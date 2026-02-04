using Claro.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace PropertyCrm.Application.Commands.Category
{
    public class CategoryPutCommand : CategoryPostPutCommand, IRequest<string>
    {
        public Guid Id { get; set; }

        public class Validator(IPropertyCrmDbContext context) : CommonValidator<CategoryPutCommand>(context);

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<CategoryPutCommand, string>
        {
            public async Task<string> Handle(CategoryPutCommand request, CancellationToken cancellationToken)
            {
                var category = await context.Category
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (category is null)
                {
                    throw new NotFoundException("Category not found");
                }

                category.Name = request.Name.ToLocalizedString();

                await context.SaveChangesAsync(cancellationToken);

                return category.Id.ToString();
            }
        }
    }
}
