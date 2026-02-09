using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Application.Models.RentalDurations
{
    public class RentalDurationShortVm
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public static RentalDurationShortVm Create(RentalDuration rentalDuration)
        {
            return new()
            {
                Id = rentalDuration.Id,
                Name = rentalDuration.Name,
            };
        }
    }
}
