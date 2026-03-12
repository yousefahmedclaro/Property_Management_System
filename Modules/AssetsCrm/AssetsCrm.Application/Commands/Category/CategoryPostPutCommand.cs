using Claro.Application.Common.Models;
using FluentValidation;

namespace PropertyCrm.Application.Commands.Category
{
    public class CategoryPostPutCommand
    {
        public string Name { get; set; }

        public class CommonValidator<T> : AbstractValidator<T> where T : CategoryPostPutCommand
        {
            public CommonValidator(IPropertyCrmDbContext context)
            {
                RuleFor(x => x.Name)
                    .NotNull()
                    .WithMessage("Name is required.");
            }
        }
    }

}
