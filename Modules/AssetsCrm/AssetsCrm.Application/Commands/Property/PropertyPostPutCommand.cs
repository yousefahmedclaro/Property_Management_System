using PropertyCrm.Domain.Enums;
using FluentValidation;

namespace PropertyCrm.Application.Commands.Property
{
    public class PropertyPostPutCommand
    {
        public Category Category { get; set; }

        public decimal Price { get; set; }

        public int Size { get; set; }

        public string Location { get; set; }

        public int FloorNumber { get; set; }

        public Guid OwnerId { get; set; }


        public class Validator: AbstractValidator<PropertyPostPutCommand>
        {
            public Validator()
            {
                RuleFor(x => x.OwnerId)
                    .NotNull()
                    .WithMessage("OwnerId is required");

                RuleFor(x => x.Category)
                    .NotNull()
                    .WithMessage("Category is required");

                RuleFor(x => x.Price)
                    .GreaterThanOrEqualTo(0)
                    .WithMessage("Price must be a non-negative value.");

                RuleFor(x => x.Size)
                    .GreaterThanOrEqualTo(0);

            }
        }
    }
}
