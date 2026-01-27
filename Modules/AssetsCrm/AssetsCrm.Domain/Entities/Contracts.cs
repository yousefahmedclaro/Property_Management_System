using Claro.Domain.Models;

namespace AssetsCrm.Domain.Entities
{
    public class Contracts : AuditableEntity<Guid>
    {
        public Property Property { get; set; }
        public Guid PropertyId { get; set; }

        public Owner Owner { get; set; }
        public Guid OwnerId { get; set; }

        public Renter Renter { get; set; }
        public Guid RenterId { get; set; }
    }
}
