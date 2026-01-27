using AssetsCrm.Domain.JsonObjects;
using Claro.Domain.Models;
using Claro.Domain.ValueObjects;

namespace AssetsCrm.Domain.Entities
{
    public class Company : AuditableEntity<Guid>
    {
        public LocalizedString Name { get; set; }

        public string? Logo { get; set; }

        public string PhoneNumber { get; set; }

        public string Mail { get; set; }

        public string TaxNumber { get; set; }

        public string TaxCard { get; set; }

        public string CommercialRegister { get; set; }

        public List<JsonTag> Tags { get; set; }

        public List<AssetProject> Projects { get; set; }

        public List<Asset> Assets { get; set; }

    }
}
