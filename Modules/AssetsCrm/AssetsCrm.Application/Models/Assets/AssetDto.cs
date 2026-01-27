using AssetsCrm.Domain.Entities;
using AssetsCrm.Domain.JsonObjects;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using Claro.Application.Common.Models;
using Claro.Domain.ValueObjects;
using Value = AssetsCrm.Domain.JsonObjects.Value;

namespace AssetsCrm.Application.Models.Assets
{
    public class AssetDto
    {
        public Guid Id { get; set; }
        public LocalizedStringDto Name { get; set; }

        public LocalizedStringDto Description { get; set; }

        public PointOnMap PointOnMap { get; set; }

        public string Location { get; set; }
        public Guid LocationId { get; set; }

        public string Company { get; set; }
        public Guid? CompanyId { get; set; }

        public ValueDto Value { get; set; }

        public ValueDto RentalValue { get; set; }

        public List<string> Images { get; set; }

        public List<ValueDto> Values { get; set; }

        public List<CommentVm> Comments { get; set; }

        public static AssetDto Create(Asset asset, IStorageLocationService locationService) => new()
        {
            Id = asset.Id,
            Name = asset.Name.ProjectTo<LocalizedStringDto, LocalizedString>(),
            Description = asset.Description.ProjectTo<LocalizedStringDto, LocalizedString>(),
            PointOnMap = asset.PointOnMap,
            Location = asset.Location.Name,
            LocationId = asset.LocationId,
            Company = asset.Company.Name,
            CompanyId = asset.CompanyId,
            Images = asset.Images.Select(c => c.Url).ToList(),
            //Value = asset.Value is not null ? ValueDto.Create(asset.Value, locationService) : new ValueDto(),
            //RentalValue = asset.RentalValue is not null
            //    ? ValueDto.Create(asset.RentalValue, locationService)
            //    : new ValueDto(),
            //Values = asset.Values?.ProjectTo<ValueDto, Value>(locationService).ToList(),
            Comments = asset.Comments?.ProjectTo<CommentVm, Comment>().ToList()
        };
    }
}
