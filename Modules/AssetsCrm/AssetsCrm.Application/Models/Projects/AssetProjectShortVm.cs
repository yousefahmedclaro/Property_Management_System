using AssetsCrm.Domain.Entities;

namespace AssetsCrm.Application.Models.Projects
{
    public class AssetProjectShortVm
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public Guid CompanyId { get; set; }


        public static AssetProjectShortVm Create(AssetProject project) => new()
        {
            Id = project.Id,
            Name = project.Name,
            CompanyId = project.CompanyId
        };
    }
}
