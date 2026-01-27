using AssetsCrm.Application.Models.Tags;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Models;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace AssetsCrm.Application.Commands.Studies
{
    public class StudiesPostPutCommon
    {
        public LocalizedStringDto Name { get; set; }

        public decimal? Value { get; set; }

        public decimal? RentalValue { get; set; }

        public IFormFile FinalReport { get; set; }

        public List<TagDto> Tags { get; set; }

        public class CommonValidator<T> : AbstractValidator<T> where T : StudiesPostPutCommon
        {
            public CommonValidator()
            {
                RuleFor(c => c.Name).LocalizedString(150);

                When(c => c.Value is not null,
                    () => { RuleFor(c => c.Value).GreaterThan(0); });

                When(c => c.RentalValue is not null,
                    () => { RuleFor(c => c.RentalValue).GreaterThan(0); });
            }
        }

    }
}
