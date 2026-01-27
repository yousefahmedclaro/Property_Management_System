using AssetsCrm.Domain.Entities;
using AssetsCrm.Domain.JsonObjects;
using Claro.Application.Common.Enums;
using Claro.Application.Common.Interfaces;

namespace AssetsCrm.Application.Models.Assets
{
    public class AssetVm
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public PointOnMap PointOnMap { get; set; }

        public string Location { get; set; }

        public string Project { get; set; }

        public Guid ProjectId { get; set; }
        public Guid CompanyId { get; set; }

        public List<string> Images { get; set; }

        //public ValueDto Value { get; set; }
        //public ValueDto RentalValue { get; set; }


        public static AssetVm Create(Asset asset, IStorageLocationService locationService) => new()
        {
            Id = asset.Id,
            Name = asset.Name,
            Description = asset.Description,
            PointOnMap = asset.PointOnMap,
            Location = asset.Location.Name,
            Project = asset.Project.Name,
            ProjectId = asset.Project.Id,
            CompanyId = asset.Project.CompanyId,
            Images = asset.Images.Select(c => locationService.GetUrl(FileType.Picture.ToString(), c.Url)).ToList(),
            //Value = asset.Value is not null
            //    ? ValueDto.Create(asset.Value, locationService)
            //    : null,
            //RentalValue = asset.RentalValue is not null
            //    ? ValueDto.Create(asset.RentalValue, locationService)
            //    : null
        };
    }
}
