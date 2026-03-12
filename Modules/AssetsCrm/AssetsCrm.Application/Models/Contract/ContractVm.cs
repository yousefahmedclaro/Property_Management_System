using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Application.Models.Contract
{
    public class ContractVm
    {
        public Guid Id { get; set; }
        public string OwnerName { get; set; }
        public string OwnerEmail { get; set; }

        public string RenterName { get; set; }
        public string RenterEmail { get; set; }

        public string Code { get; set; }
        public string PropertyLocation { get; set; }
        public decimal PropertySize { get; set; }
        public string propertyCategory { get; set; }
        public string PropertyRentDuration { get; set; }

        public decimal ContractPrice { get; set; }
        public DateTimeOffset ContractStartDate { get; set; }
        public DateTimeOffset ContractEndDate { get; set; }


        public static ContractVm Create(Contracts contracts)
        {
            return new()
            {
                Id                   = contracts.Id,
                OwnerName            = contracts.Owner.Name,
                OwnerEmail           = contracts.Owner.Email,
                RenterName           = contracts.Renter.Name,
                RenterEmail          = contracts.Renter.Email,
                Code                 = contracts.Property.Code ?? "N/A",
                PropertySize         = contracts.Property.Size,
                PropertyLocation     = contracts.Property?.Location?.Name ?? "N/A",
                propertyCategory     = contracts.Property.Category.Name,
                PropertyRentDuration = contracts.RentalDuration?.Name ?? "N/A",
                ContractPrice        = contracts.ContractCost,
                ContractStartDate    = contracts.StartDate,
                ContractEndDate      = contracts.StartDate.AddMonths(contracts.Duration)
            };
        }
    }
}
