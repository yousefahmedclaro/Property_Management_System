using Claro.Domain.Models;

namespace AssetsCrm.Domain.Entities
{
    public class OrderAssets : AuditableEntity<Guid>
    {
        public Asset Asset { get; set; }
        public Guid AssetId { get; set; }

        public AssetProject AssetProject { get; set; }
        public Guid AssetProjectId { get; set; }
    }
}
