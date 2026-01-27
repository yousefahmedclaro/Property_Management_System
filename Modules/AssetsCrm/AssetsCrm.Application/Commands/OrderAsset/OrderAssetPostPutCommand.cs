using Claro.Application.Common.Models;
using Claro.Domain.ValueObjects;
using FluentValidation;

namespace AssetsCrm.Application.Commands.OrderAsset
{
    public class OrderAssetPostPutCommand
    {
        public Guid CompanyId { get; set; }

        public LocalizedString Name { get; set; }

        public List<Guid> assetsIds { get; set; } 

        public string requirements { get; set; }

        public string notes { get; set; }

        public string requestSource { get; set; }         


        public class CommonValidator<T> : AbstractValidator<T> where T : OrderAssetPostPutCommand
        {
            public CommonValidator()
            {
                RuleFor(x => x.CompanyId).NotEmpty().WithMessage("company can not be null");

                RuleFor(x => x.assetsIds).NotEmpty().WithMessage("Assets can not be null");
            }
        }
    }
}
