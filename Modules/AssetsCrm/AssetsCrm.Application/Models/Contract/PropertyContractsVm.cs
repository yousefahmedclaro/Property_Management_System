using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Application.Models.Contract
{
    public class PropertyContractsVm
    {
        public string PropertyCode { get; set; }

        public string PropertyCategory { get; set; }

        public string PropertyLocation { get; set; }

        public bool IsAvailable { get; set; }

        public int NumberOfContracts { get; set; }

        public DateTimeOffset ContractStartDate { get; set; }

        public DateTimeOffset ContractEndDate { get; set; }

        public string ContractDuration { get; set; }

        public decimal ContractPrice { get; set; }

        public string OwnerName { get; set; }

        public string RenterName { get; set; }

        public static PropertyContractsVm Create(Contracts contract, IPropertyCrmDbContext context = default)
        {
            return new PropertyContractsVm()
            {
                PropertyCode = contract.Property.Code,
                PropertyCategory = contract.Property?.Category?.Name ?? "N/A",
                PropertyLocation = contract.Property?.Location?.Name ?? "N/A",
                IsAvailable = contract.Property.IsAvailable,
                NumberOfContracts = context.Contracts.Count(x => x.Property.Id == contract.PropertyId),
                ContractStartDate = contract.StartDate,
                ContractDuration = contract.RentalDuration?.Name ?? "N/A",
                ContractPrice = contract.ContractCost,
                ContractEndDate = contract.StartDate.AddMonths(contract.Duration),
                OwnerName = contract.Owner.Name,
                RenterName = contract.Renter.Name,
            };
        }
    }
}
