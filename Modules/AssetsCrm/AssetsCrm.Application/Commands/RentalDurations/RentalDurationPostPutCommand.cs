using FluentValidation;

namespace PropertyCrm.Application.Commands.RentalDurations
{
    public class RentalDurationPostPutCommand
    {
        public string Name { get; set; }

        public int Months { get; set; }

        public class CommonValidator<T> : AbstractValidator<T> where T : RentalDurationPostPutCommand
        {
            public CommonValidator(IPropertyCrmDbContext context)
            {
                RuleFor(x => x.Name)
                    .NotNull()
                    .WithMessage("Name is required.");

                RuleFor(x => x.Months)
                    .GreaterThan(0)
                    .WithMessage("Duration must be greater than 0 months.");
            }
        }
    }
}
