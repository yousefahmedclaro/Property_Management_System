using Claro.Application.Common.Models;

namespace PropertyCrm.Application.Models.Renter
{
    public class RenterShortVm 
    {
        public Guid Id { get; set; }

        public LocalizedStringDto Name { get; set; }

        public static RenterShortVm Create(Domain.Entities.Renter renter)
        {
            return new()
            {
                Id = renter.Id,
                Name = LocalizedStringDto.Create(renter.Name),
            };
        }
    }
}
