using Claro.Application.Common.Extensions;
using Claro.Application.Common.Models;
using FluentValidation;

namespace AssetsCrm.Application.Commands.Locations
{
    public class AssetLocationPostPutCommon
    {
        public LocalizedStringDto Name { get; set; }

        public class CommonValidator<T> : AbstractValidator<T> where T : AssetLocationPostPutCommon
        {
            public CommonValidator() => RuleFor(c => c.Name).LocalizedString(1500);
        }
    }
}
