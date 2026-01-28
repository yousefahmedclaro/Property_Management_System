using AssetsCrm.Domain.Entities;
using AssetsCrm.Domain.Enums;
using Claro.Domain.Models;

namespace AssetsCrm.Domain.Entities
{
    public class Property : AuditableEntity<Guid>
    {
        public string Code { get; set; }

        public Category Category { get; set; }

        public decimal Price { get; set; }

        public int Size { get; set; }

        public bool IsAvailable { get; set; } = true;

        public string Location { get; set; }

        public int FloorNumber { get; set; }

        public List<Contracts> Contracts { get; set; }

        public Owner Owner { get; set; }
        public Guid OwnerId { get; set; }

    }
}
