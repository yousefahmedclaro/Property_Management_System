using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Enums;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Interfaces;
using Claro.Application.Common.Models;
using Claro.Domain.ValueObjects;

namespace AssetsCrm.Application.Models.Companies
{
    public class CompanyDto
    {
        public Guid Id { get; set; }

        public LocalizedStringDto Name { get; set; }

        public string? Logo { get; set; }

        public int NumberOfAsset { get; set; }

        public double TotalAssetValue { get; set; }

        public double TotalAssetRevenue { get; set; }

        public string Mail { get; set; }

        public string TaxNumber { get; set; }

        public string TaxCard { get; set; }

        public string CommercialRegister { get; set; }


        public static CompanyDto Create(Company company, IStorageLocationService locationService) => new()
        {
            Id = company.Id,
            Name = company.Name.ProjectTo<LocalizedStringDto, LocalizedString>(),
            //Logo = locationService.GetUrl(FileType.Picture.ToString(), company.Logo),
            NumberOfAsset = company.Projects?.SelectMany(c => c.Assets).Count() ?? 0,
            //TotalAssetValue = company.Projects?
            //    .SelectMany(c => c.Assets)
            //    .Select(c => c.Value)
            //    .Where(c => !c?.IsRental ?? false).Sum(c => c.Prise) ?? 0,
            //TotalAssetRevenue = company.Projects?
            //    .SelectMany(c => c.Assets)
            //    .Select(c => c.RentalValue)
            //.Where(c => c?.IsRental ?? false).Sum(c => c.Prise) ?? 0
        };
    }
}
