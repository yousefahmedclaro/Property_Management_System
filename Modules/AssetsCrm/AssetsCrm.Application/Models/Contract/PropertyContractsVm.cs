using Microsoft.EntityFrameworkCore;
using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Application.Models.Contract
{
    public class PropertyContractsVm
    {
        public string PropertyCode { get; set; }

        public bool IsAvailable { get; set; }

        public int NumberOfContracts { get; set; }

        public DateTimeOffset ContractStartDate { get; set; }

        public DateTimeOffset ContractEndDate { get; set; }

        public int ContractDuration { get; set; }

        public string OwnerName { get; set; }

        public string RenterName { get; set; }

        public static PropertyContractsVm Create(Contracts contract, IPropertyCrmDbContext context = default)
        {
            return new()
            {
                PropertyCode = contract.Property.Code,
                IsAvailable = contract.Property.IsAvailable,
                NumberOfContracts = context.Contracts.Count(x => x.Property.Id == contract.PropertyId),
                ContractStartDate = contract.StartDate,
                ContractDuration = contract.Duration,
                ContractEndDate = contract.StartDate.AddMonths(contract.Duration),
                OwnerName = contract.Owner.Name,
                RenterName = contract.Renter.Name,
            };
        }
    }
}
