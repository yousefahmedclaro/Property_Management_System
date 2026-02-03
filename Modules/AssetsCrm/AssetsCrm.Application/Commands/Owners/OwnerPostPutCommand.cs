using Claro.Application.Common.Models;
using FluentValidation;

namespace PropertyCrm.Application.Commands.Owner
{
    public class OwnerPostPutCommand
    {
        public LocalizedStringDto Name { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }



        public class CommonValidator<T> : AbstractValidator<T> where T : OwnerPostPutCommand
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
                    .Must(phone => new OwnerPostPutCommand().ValidatePhoneNumber(phone))
                    .WithMessage("phone number format is wrong")
                    .NotEmpty()
                    .WithMessage("Phone number is required.");
            }
        }

        public bool ValidatePhoneNumber(string phoneNumber) => phoneNumber.Length == 11;
    }
}
