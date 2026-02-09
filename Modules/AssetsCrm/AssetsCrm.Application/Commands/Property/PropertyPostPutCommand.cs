using FluentValidation;

namespace PropertyCrm.Application.Commands.Property
{
    public class PropertyPostPutCommand
    {
        public Guid OwnerId { get; set; }

        public Guid CategoryId { get; set; }

        public Guid LocationId { get; set; }

        public string Code { get; set; }

        public decimal Price { get; set; }

        public int Size { get; set; }

        public int BuildingNumber { get; set; }

        public List<Guid> AllowedRentalDurationIds { get; set; }


        public class CommonValidator<T> : AbstractValidator<T> where T : PropertyPostPutCommand
        {
            public CommonValidator(IPropertyCrmDbContext context)
            {
                RuleFor(x => x.OwnerId)
                    .NotNull()
                    .WithMessage("Owner Id is required");

                RuleFor(x => x.LocationId)
                    .NotNull()
                    .WithMessage("Location Id is required");

                RuleFor(x => x.CategoryId)
                    .NotNull()
                    .WithMessage("Category Id is required");

                RuleFor(x => x.Price)
                    .NotEmpty()
                    .WithMessage("price is required")
                    .GreaterThan(0)
                    .WithMessage("Price must be greater than 0");

                RuleFor(x => x.Size)
                    .NotEmpty()
                    .WithMessage("size is required")
                    .GreaterThan(0)
                    .WithMessage("size must be greater than 0");

                RuleFor(x => x.AllowedRentalDurationIds.Count)
                    .GreaterThan(0)
                    .WithMessage("Property should have atleast one duration");
            }
        }
    }
}
