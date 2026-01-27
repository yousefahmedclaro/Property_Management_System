using AssetsCrm.Domain.JsonObjects;
using Claro.Domain.Models;
using Claro.Domain.ValueObjects;

namespace AssetsCrm.Domain.Entities
{
    public class AssetLocation : AuditableEntity<Guid>
    {
        public LocalizedString Name { get; set; }

        public List<Asset> Assets { get; set; }

        public List<JsonTag> Tags { get; set; }
    }
}
