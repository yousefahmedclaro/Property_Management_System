using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace PropertyCrm.Application.Commands.Category
{
    public class CategoryPostCommand : CategoryPostPutCommand, IRequest<string>
    {
        public class Validator(IPropertyCrmDbContext context) : CommonValidator<CategoryPostCommand>(context);

        public class Handler(IPropertyCrmDbContext context) : IRequestHandler<CategoryPostCommand, string>
        {
            public async Task<string> Handle(CategoryPostCommand request, CancellationToken cancellationToken)
            {
                var category = new Domain.Entities.Category
                {
                    Name = request.Name.ToLocalizedString(),
                };

                context.Category.Add(category);

                await context.SaveChangesAsync(cancellationToken);

                return category.Id.ToString();
            }
        }
    }
}
