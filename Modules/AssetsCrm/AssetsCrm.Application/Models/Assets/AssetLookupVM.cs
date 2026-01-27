using AssetsCrm.Domain.Entities;

namespace AssetsCrm.Application.Models.Assets
{
    public class AssetLookupVM
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public static AssetLookupVM Create(Asset asset) => new()
        {
            Id = asset.Id,
            Name = asset.Name,
        };
    }
}
