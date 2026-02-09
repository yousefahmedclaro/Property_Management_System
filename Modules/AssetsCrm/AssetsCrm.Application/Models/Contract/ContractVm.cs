using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Application.Models.Contract
{
    public class ContractVm
    {
        public string OwnerName { get; set; }

        public string OwnerEmail { get; set; }

        public string RenterName { get; set; }

        public string RenterEmail { get; set; }

        public string PropertyLocation { get; set; }

        public decimal PropertySize { get; set; }

        public decimal ContractPrice { get; set; }

        public DateTimeOffset ContractStartDate { get; set; }

        //public DateTimeOffset ContractEndDate { get; set; }

        public static ContractVm Create(Contracts contracts)
        {
            return new()
            {
                OwnerName = contracts.Owner.Name,
                OwnerEmail = contracts.Owner.Email,
                RenterName = contracts.Renter.Name,
                RenterEmail = contracts.Renter.Email,
                PropertySize = contracts.Property.Size,
                ContractPrice = contracts.ContractCost,
                ContractStartDate = contracts.StartDate,
                //ContractEndDate = contracts.StartDate.AddDays(contracts.Duration)
            };
        }
    }
}
