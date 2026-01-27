using AssetsCrm.Domain.Entities;

namespace AssetsCrm.Application.Models.Locations
{
    public class AssetLocationShortVm
    {
        public Guid Id { get; set; }

        public string Name { get; set; }


        public static AssetLocationShortVm Create(AssetLocation project) => new()
        {
            Id = project.Id,
            Name = project.Name
        };
    }
}
