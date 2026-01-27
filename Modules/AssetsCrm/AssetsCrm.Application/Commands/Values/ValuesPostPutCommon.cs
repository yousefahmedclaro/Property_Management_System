using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application.Commands.Values
{
    public class ValuesPostPutCommon
    {
        public Guid studyId { get; set; }

        public double Value { get; set; }

        public IFormFile Report { get; set; }

        public bool IsFinal { get; set; }

        public bool Detailed { get; set; }

        public bool IsRental { get; set; }

        public class CommonValidator<T> : AbstractValidator<T> where T : ValuesPostPutCommon
        {
            public CommonValidator(IPropertyCrmDbContext context)
            {
                //RuleFor(c => c.Value).GreaterThan(0);

                RuleFor(c => c.studyId).MustAsync(AssetIsExists)
                    .WithMessage("The study you entered is not fount or deleted");

                Task<bool> AssetIsExists(Guid id, CancellationToken ct)
                {
                    return context.Studies.AsNoTracking().AnyAsync(c => c.Id == id, ct);
                }
            }
        }
    }
}
