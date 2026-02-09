using Claro.Domain.Models;

namespace PropertyCrm.Domain.Entities
{
    public class RentalDuration : AuditableEntity<Guid>
    {
        public int Months { get; set; }

        public string Name { get; set; }

        public List<PropertyRentalDuration> Properties { get; set; }

        public List<Contracts> Contracts { get; set; }

    }
}
