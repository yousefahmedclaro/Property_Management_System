using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Models;
using Claro.Domain.ValueObjects;

namespace AssetsCrm.Application.Models.Locations
{
    public class AssetLocationDto
    {
        public Guid Id { get; set; }

        public LocalizedStringDto Name { get; set; }

        public int NumberOfAsset { get; set; }

        //public double TotalAssetValue { get; set; }

        //public double TotalAssetRevenue { get; set; }

        //public double CompletionPercentage { get; set; }

        public static AssetLocationDto Create(AssetLocation location) => new()
        {
            Id = location.Id,
            Name = location.Name.ProjectTo<LocalizedStringDto, LocalizedString>(),
            NumberOfAsset = location.Assets.Count,
            //TotalAssetValue = location.Assets.Where(c => !c.Value?.IsRental ?? false).Sum(c => c.Value?.Prise ?? 0),
            //TotalAssetRevenue = location.Assets.Where(c => c.RentalValue?.IsRental ?? false)
            //    .Sum(c => c.RentalValue?.Prise ?? 0),
            //CompletionPercentage = location.Assets.Any()
            //    ? location.Assets.Count(c => c.Values?.Any() ?? false)
            //    / (float) location.Assets.Count() * 100
            //    : 0
        };
    }
}
