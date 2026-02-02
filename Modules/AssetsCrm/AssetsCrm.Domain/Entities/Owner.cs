using Claro.Domain.Models;
using Claro.Domain.ValueObjects;

namespace PropertyCrm.Domain.Entities
{
    public class Owner : AuditableEntity<Guid>
    {
        public LocalizedString Name { get; set; }

        public string Email { get; set; }

        public decimal Budget  { get; set; }

        public string PhoneNumber { get; set; }

        public bool IsActive { get; set; } = true;

        public List<Contracts> Contracts { get; set; }

        public List<Property> Properities { get; set; }

    }
}
