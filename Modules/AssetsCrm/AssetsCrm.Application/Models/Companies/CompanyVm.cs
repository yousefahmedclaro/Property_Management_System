using AssetsCrm.Domain.Entities;

namespace AssetsCrm.Application.Models.Companies
{
    public class CompanyVm
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public int NumberOfAsset { get; set; }

        public double TotalAssetValue { get; set; }

        public double TotalAssetRevenue { get; set; }

        public string Mail { get; set; }

        public string TaxNumber { get; set; }

        public string TaxCard { get; set; }

        public string CommercialRegister { get; set; }

        public static CompanyVm Create(Company company) => new()
        {
            Id = company.Id,
            Name = company.Name,
            NumberOfAsset = company.Projects?.SelectMany(c => c.Assets).Count() ?? 0,
            //TotalAssetValue = company.Projects?
            //    .SelectMany(c => c.Assets)
            //    .Select(c => c.Value)
            //    .Where(c => !c?.IsRental ?? false).Sum(c => c.Prise) ?? 0,
            //TotalAssetRevenue = company.Projects?
            //    .SelectMany(c => c.Assets)
            //    .Select(c => c.RentalValue)
            //    .Where(c => c?.IsRental ?? false).Sum(c => c.Prise) ?? 0,
            Mail = company.Mail,
            TaxNumber = company.TaxNumber,
            TaxCard = company.TaxCard,
            CommercialRegister = company.CommercialRegister
        };
    }
}
