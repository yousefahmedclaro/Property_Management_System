using Claro.Domain.Models;

namespace PropertyCrm.Domain.Entities
{
    public class PropertyRentalDuration : AuditableEntity<Guid>
    {
        public Guid? PropertyId { get; set; }
        public Property? Property { get; set; }

        public Guid? RentalDurationId { get; set; }
        public RentalDuration? RentalDuration { get; set; }

    }
}
