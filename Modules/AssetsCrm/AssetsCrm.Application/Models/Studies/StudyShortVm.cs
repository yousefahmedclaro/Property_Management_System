using AssetsCrm.Domain.Entities;

namespace AssetsCrm.Application.Models.Studies
{
    public class StudyShortVm
    {
        public Guid Id  { get; set; }

        public string Name { get; set; }

        public static StudyShortVm Create(Study study) => new()
        {
            Id = study.Id,
            Name = study.Name
        };
    }
}
