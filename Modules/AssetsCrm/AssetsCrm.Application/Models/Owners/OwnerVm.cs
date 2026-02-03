using PropertyCrm.Domain.Entities;
using Claro.Application.Common.Models;

namespace PropertyCrm.Application.Models.Owners
{
    public class OwnerVm
    {
        public LocalizedStringDto Name { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public decimal IncomeBalance { get; set; }

        public static OwnerVm Create(Owner owner)
        {
            return new()
            {
                Name = LocalizedStringDto.Create(owner.Name),
                PhoneNumber = owner.PhoneNumber,
                Email = owner.Email,
                IncomeBalance = owner.Budget,
            };
        }
    }
}
