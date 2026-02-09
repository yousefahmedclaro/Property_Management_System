using FluentValidation;
namespace PropertyCrm.Application.Commands.Buyer
{
    public class RenterPostPutCommand
    {
        public string Name { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public decimal Budget { get; set; }


        public class CommonValidator<T> : AbstractValidator<T> where T : RenterPostPutCommand
        {
            public CommonValidator(IPropertyCrmDbContext context)
            {
                RuleFor(x => x.Name)
                    .NotNull()
                    .WithMessage("Name is required.");

                RuleFor(x => x.Email)
                    .NotEmpty()
                    .WithMessage("Email is required.")
                    .EmailAddress()
                    .WithMessage("Invalid email format.");

                RuleFor(x => x.PhoneNumber)
                    .Must(phone => new RenterPostPutCommand().ValidatePhoneNumber(phone))
                    .WithMessage("phone number format is wrong")
                    .NotEmpty()
                    .WithMessage("Phone number is required.");

                RuleFor(x => x.Budget)
                    .NotEmpty()
                    .WithMessage("budget is required")
                    .GreaterThanOrEqualTo(0)
                    .WithMessage("Budget must be a non-negative value.");
            }
        }

        public bool ValidatePhoneNumber(string phoneNumber) => phoneNumber.Length == 11;

    }
}
