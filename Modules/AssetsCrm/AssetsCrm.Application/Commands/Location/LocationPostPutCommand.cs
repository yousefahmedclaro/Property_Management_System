using Claro.Application.Common.Models;
using FluentValidation;

namespace PropertyCrm.Application.Commands.Location
{
    public class LocationPostPutCommand
    {
        public LocalizedStringDto Name { get; set; }

        public Guid? ParentLocationId { get; set; }

        public class CommonValidator<T> : AbstractValidator<T> where T : LocationPostPutCommand
        {
            public CommonValidator(IPropertyCrmDbContext context)
            {
                RuleFor(x => x.Name)
                    .NotNull()
                    .WithMessage("Name is required.");

                RuleFor(x => x.Name.Ar)
                    .NotEmpty()
                    .WithMessage("Arabic name is required.");

                RuleFor(x => x.Name.En)
                    .NotEmpty()
                    .WithMessage("English name is required.");
            }
        }
    }
}
