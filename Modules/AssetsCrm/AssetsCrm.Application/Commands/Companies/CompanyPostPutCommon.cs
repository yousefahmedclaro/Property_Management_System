using Claro.Application.Common.Extensions;
using Claro.Application.Common.Models;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace AssetsCrm.Application.Commands.Companies
{
    public class CompanyPostPutCommon
    {
        public LocalizedStringDto Name { get; set; }

        public IFormFile Logo { get; set; }

        public string Mail { get; set; }

        public string TaxNumber { get; set; }

        public string TaxCard { get; set; }

        public string CommercialRegister { get; set; }

        public string phoneNumber { get; set; }

        public class CommonValidator<T> : AbstractValidator<T> where T : CompanyPostPutCommon
        {
            public CommonValidator()
            {
                RuleFor(c => c.Name).LocalizedString(1500);

                RuleFor(c => c.TaxNumber).MustAsync(async (taxNumber, cancellation) =>
                {
                    if (string.IsNullOrWhiteSpace(taxNumber))
                    {
                        return true;
                    }
                    await Task.CompletedTask;
                    return taxNumber.Length == 9;
                }).WithMessage("Tax number must be = 9 characters");
            }
        }
    }
}
