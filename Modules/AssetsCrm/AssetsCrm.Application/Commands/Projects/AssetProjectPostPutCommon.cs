using Claro.Application.Common.Extensions;
using Claro.Application.Common.Models;
using FluentValidation;

namespace AssetsCrm.Application.Commands.Projects
{
    public class AssetProjectPostPutCommon
    {
        public LocalizedStringDto Name { get; set; }

        public class CommonValidator<T> : AbstractValidator<T> where T : AssetProjectPostPutCommon
        {
            public CommonValidator() => RuleFor(c => c.Name).LocalizedString(1500);
        }
    }
}
