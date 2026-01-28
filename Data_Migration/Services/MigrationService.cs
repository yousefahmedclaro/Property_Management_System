using AssetsCrm.Domain.Entities;
using AssetsCrm.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Data_Migration.Services
{
    public class MigrationService
    {
        public async Task ExecuteMigrationAsync(PropertyCRMDbContext sourceDb,PropertyCRMDbContext targetDb)
        {
            await MigrateCompaniesAsync(sourceDb, targetDb);

            await MigrateAssetLocationsAsync(sourceDb, targetDb);

            await MigrateAssetProjectsAsync(sourceDb, targetDb);

            await MigrateAssetsWithCompanyIdAsync(sourceDb, targetDb);

            await MigrateStudiesAsync(sourceDb, targetDb);

            await PopulateOrderAssetsAsync(targetDb);
        }

        private async Task MigrateCompaniesAsync(PropertyCRMDbContext source,PropertyCRMDbContext target)
        {
            var companies = await source.Companies.AsNoTracking().ToListAsync();

            var existingIds = await target.Companies.Select(c => c.Id).ToListAsync();

            var existingSet = new HashSet<Guid>(existingIds);

            var newCompanies = companies.Where(c => !existingSet.Contains(c.Id)).ToList();

            if (newCompanies.Any())
            {
                await target.Companies.AddRangeAsync(newCompanies);

                await target.SaveChangesAsync();
            }
        }

        private async Task MigrateAssetLocationsAsync(PropertyCRMDbContext source, PropertyCRMDbContext target)
        {
            var locations = await source.Locations.AsNoTracking().ToListAsync();

            await target.Locations.AddRangeAsync(locations);

            await target.SaveChangesAsync();
        }

        private async Task MigrateAssetProjectsAsync(PropertyCRMDbContext source, PropertyCRMDbContext target)
        {
            var projects = await source.Orders.AsNoTracking().ToListAsync();

            await target.Orders.AddRangeAsync(projects);

            await target.SaveChangesAsync();
        }

        private async Task MigrateAssetsWithCompanyIdAsync(PropertyCRMDbContext source, PropertyCRMDbContext target)
        {
            var assetsWithProjects = await source.Assets.Include(a => a.Project).AsNoTracking().ToListAsync();

            foreach (var asset in assetsWithProjects)
            {
                if (asset.CompanyId == null || asset.CompanyId == Guid.Empty)
                {
                    if (asset.Project != null && asset.Project.CompanyId != Guid.Empty)
                        asset.CompanyId = asset.Project.CompanyId;
                }
                target.Assets.Add(asset);
            }
            await target.SaveChangesAsync();
        }

        private async Task MigrateStudiesAsync(PropertyCRMDbContext source, PropertyCRMDbContext target)
        {
            var studies = await source.Studies.AsNoTracking().ToListAsync();

            await target.Studies.AddRangeAsync(studies);

            await target.SaveChangesAsync();
        }

        private async Task PopulateOrderAssetsAsync(PropertyCRMDbContext target)
        {
            var assetsWithProjects = await target.Assets
                .Where(a => a.ProjectId != null && a.ProjectId != Guid.Empty)
                .Select(a => new
                {
                    a.Id,
                    a.ProjectId,
                    a.CreatedBy,
                }).ToListAsync();

            var orderAssets = assetsWithProjects.Select(asset => new OrderAssets
            {
                Id = Guid.NewGuid(),
                AssetId = asset.Id,
                AssetProjectId = asset.ProjectId,
                CreatedBy = asset.CreatedBy ?? "joe",
            }).ToList();

            await target.AssetsOrders.AddRangeAsync(orderAssets);

            await target.SaveChangesAsync();
        }
    }
}
