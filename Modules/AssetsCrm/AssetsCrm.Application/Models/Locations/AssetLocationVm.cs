using AssetsCrm.Domain.Entities;

namespace AssetsCrm.Application.Models.Locations
{
    public class AssetLocationVm
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public int NumberOfAsset { get; set; }

        //public double TotalAssetValue { get; set; }

        //public double TotalAssetRevenue { get; set; }

        public double CompletionPercentage { get; set; }

        public static AssetLocationVm Create(AssetLocation location) => new()
        {
            Id = location.Id,
            Name = location.Name,
            NumberOfAsset = location.Assets.Count,
            //TotalAssetValue = location.Assets.Sum(c => c.Value?.Prise ?? 0),
            //TotalAssetRevenue = location.Assets.Where(c => c.RentalValue?.IsRental ?? false)
            //    .Sum(c => c.RentalValue?.Prise ?? 0),
            //CompletionPercentage = location.Assets.Any()
            //    ? location.Assets.Count(c => c.Values?.Any() ?? false)
            //    / (float) location.Assets.Count() * 100
            //    : 0
        };
    }
}
