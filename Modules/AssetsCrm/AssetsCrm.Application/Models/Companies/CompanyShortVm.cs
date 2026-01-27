using AssetsCrm.Domain.Entities;

namespace AssetsCrm.Application.Models.Companies
{
    public class CompanyShortVm
    {
        public Guid Id { get; set; }

        public string Name { get; set; }


        public static CompanyShortVm Create(Company company) => new()
        {
            Id = company.Id,
            Name = company.Name
        };
    }
}
