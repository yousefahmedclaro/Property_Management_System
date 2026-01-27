using AssetsCrm.Domain.Entities;
using AssetsCrm.Domain.JsonObjects;
using AssetsCrm.Domain.JsonObjects;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Models;
using Claro.Domain.ValueObjects;

namespace AssetsCrm.Application.Models.Projects
{
    public class AssetProjectDto
    {
        public Guid Id { get; set; }

        public LocalizedStringDto Name { get; set; }

        public string CompanyName { get; set; }
        public Guid CompanyId { get; set; }

        public int NumberOfAsset { get; set; }

        public List<OrderStatus> Status { get; set; }


        //public double TotalAssetValue { get; set; }

        //public double TotalAssetRevenue { get; set; }

        public float CompletionPercentage { get; set; }
        public static AssetProjectDto Create(AssetProject project) => new()
        {
            Id = project.Id,
            Name = project.Name.ProjectTo<LocalizedStringDto, LocalizedString>(),
            CompanyName = project.Company.Name,
            CompanyId = project.Company.Id,
            NumberOfAsset = project.Assets.Count,
            Status = project.Status,
            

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
