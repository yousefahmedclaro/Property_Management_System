using Claro.Domain.Models;
using Claro.Domain.ValueObjects;

namespace PropertyCrm.Domain.Entities
{
    public class Location : AuditableEntity<Guid>
    {
        public LocalizedString Name { get; set; }

        public List<Property> Properities { get; set; }

    }
}
