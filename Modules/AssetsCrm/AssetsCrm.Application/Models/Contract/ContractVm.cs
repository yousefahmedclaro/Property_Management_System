using PropertyCrm.Domain.Entities;
using Claro.Application.Common.Models;

namespace PropertyCrm.Application.Models.Contract
{
    public class ContractVm
    {
        public LocalizedStringDto OwnerName { get; set; }

        public string OwnerEmail { get; set; }

        public LocalizedStringDto RenterName { get; set; }

        public string RenterEmail { get; set; }

        public string PropertyLocation { get; set; }

        public decimal PropertySize { get; set; }

        public decimal ContractPrice { get; set; }

        public DateTimeOffset ContractStartDate { get; set; }

        public DateTimeOffset ContractEndDate { get; set; }

        public static ContractVm Create(Contracts contracts)
        {
            return new()
            {
                OwnerName = LocalizedStringDto.Create(contracts.Owner.Name),
                OwnerEmail = contracts.Owner.Email,
                RenterName = LocalizedStringDto.Create(contracts.Renter.Name),
                RenterEmail = contracts.Renter.Email,
                PropertyLocation = contracts.Property.stringLocation,
                PropertySize = contracts.Property.Size,
                //ContractPrice = contracts.MonthlyRentAmount,
                ContractStartDate = contracts.StartDate,
                //ContractEndDate = contracts.EndDate,
            };
        }
    }
}
