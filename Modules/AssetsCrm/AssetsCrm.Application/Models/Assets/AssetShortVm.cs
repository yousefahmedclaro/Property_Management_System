using AssetsCrm.Domain.Entities;
using AssetsCrm.Domain.JsonObjects;

namespace AssetsCrm.Application.Models.Assets
{
    public class CompanyGroup
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public List<ProjectGroup> Projects { get; set; }

        public static CompanyGroup Create(Company company) => new()
        {
            Id = company.Id,
            Name = company.Name,
            Projects = company.Projects.Select(ProjectGroup.Create).ToList()
        };
    }

    public class ProjectGroup
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public List<AssetShortVm> Assets { get; set; }


        public static ProjectGroup Create(AssetProject project) => new()
        {
            Id = project.Id,
            Name = project.Name,
            Assets = project.Assets?.Select(c => new AssetShortVm
            {
                Id = c.Id,
                PointOnMap = c.PointOnMap
            }).ToList()
        };
    }


    public class AssetShortVm
    {
        public Guid Id { get; set; }

        public PointOnMap PointOnMap { get; set; }
    }
}
