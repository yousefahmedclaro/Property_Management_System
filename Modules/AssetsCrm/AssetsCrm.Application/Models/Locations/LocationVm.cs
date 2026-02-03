using Claro.Application.Common.Models;
using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Application.Models.Locations
{
    public class LocationVm
    {
        public Guid Id { get; set; }

        public LocalizedStringDto Name { get; set; }

        public static LocationVm Create(Location location)
        {
            return new()
            {
                Id = location.Id,
                Name = LocalizedStringDto.Create(location.Name),
            };
        }
    }
}
