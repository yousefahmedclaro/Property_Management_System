using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Application.Models.Owners
{
    public class OwnerVm
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public decimal IncomeBalance { get; set; }

        public static OwnerVm Create(Owner owner)
        {
            return new()
            {
                Id  = owner.Id,
                Name = owner.Name,
                PhoneNumber = owner.PhoneNumber,
                Email = owner.Email,
                IncomeBalance = owner.Budget,
            };
        }
    }
}
