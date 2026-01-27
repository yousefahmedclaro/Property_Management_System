using AssetsCrm.Domain.Entities;
using AssetsCrm.Domain.JsonObjects;
using AssetsCrm.Domain.JsonObjects;

namespace AssetsCrm.Application.Models.Projects
{
    public class AssetProjectVm
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string CompanyName { get; set; }

        public int NumberOfAsset { get; set; }
        public List<OrderStatus> OrderStatus { get; set; }

        //public double TotalAssetValue { get; set; }

        //public double TotalAssetRevenue { get; set; }

        //public float CompletionPercentage { get; set; }

        public static AssetProjectVm Create(AssetProject project) => new()
        {
            Id = project.Id,
            Name = project.Name,
            CompanyName = project.Company.Name,
            NumberOfAsset = project.Assets.Count,
            OrderStatus = project.Status
            //TotalAssetValue = project.Assets.Where(c => !c.Value?.IsRental ?? false).Sum(c => c.Value?.Prise ?? 0),
            //TotalAssetRevenue = project.Assets.Where(c => c.RentalValue?.IsRental ?? false)
            //    .Sum(c => c.RentalValue?.Prise ?? 0),
            //CompletionPercentage = project.Assets.Any()
            //    ? project.Assets.Count(c => c.Values?.Any() ?? false)
            //    / (float) project.Assets.Count() * 100
            //    : 0
        };
    }
}
