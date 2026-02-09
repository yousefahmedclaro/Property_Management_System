using PropertyCrm.Domain.Enums;
using Claro.Domain.Models;

namespace PropertyCrm.Domain.Entities
{
    public class Property : AuditableEntity<Guid>
    {
        public string Code { get; set; }

        public decimal Price { get; set; }

        public int Size { get; set; }

        public bool IsAvailable { get; set; } = true;

        public Location? Location { get; set; }
        public Guid? LocationId { get; set; }

        public int FloorNumber { get; set; }

        public List<Contracts> Contracts { get; set; }

        public Owner Owner { get; set; }
        public Guid OwnerId { get; set; }

        public Category? Category { get; set; }
        public Guid? CategoryId { get; set; }

        public List<PropertyRentalDuration> AllowedRentalDurations { get; set; }

    }
}
