using Claro.Application.Common.Models;

namespace PropertyCrm.Application.Models.Renter
{
    public class RenterVm
    {
        public LocalizedStringDto Name { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public decimal Budget { get; set; }

        public static RenterVm Create(PropertyCrm.Domain.Entities.Renter renter)
        {
            return new()
            {
                Name = LocalizedStringDto.Create(renter.Name),
                PhoneNumber = renter.PhoneNumber,
                Email = renter.Email,
                Budget = renter.Budget,
            };
        }
    }
}
