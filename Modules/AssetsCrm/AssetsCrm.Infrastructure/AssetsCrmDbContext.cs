using AssetsCrm.Application;
using AssetsCrm.Domain.Entities;
using AssetsCrm.Infrastructure.Configurations;
using Claro.Application;
using Claro.Application.Common.Interfaces;
using Claro.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Infrastructure
{
    public class AssetsCrmDbContext(
        IApplicationUserService currentUserService,
        IDateTime dateTime,
        DbContextOptions<AssetsCrmDbContext> options,
        IHttpContextAccessor httpContextAccessor)
        : ClaroDbContext<AssetsCrmDbContext>(currentUserService, dateTime, options, httpContextAccessor),
            IAssetsCrmDbContext
    {
        public DbSet<Asset> Assets => Set<Asset>();

        public DbSet<Company> Companies => Set<Company>();

        public DbSet<AssetLocation> Locations => Set<AssetLocation>();

        public DbSet<AssetProject> Orders => Set<AssetProject>();
        public DbSet<Study> Studies => Set<Study>();

        public DbSet<OrderAssets> AssetsOrders => Set<OrderAssets>();

        public DbSet<Tag> Tags => Set<Tag>();

        protected override void OnModelCreating(ModelBuilder builder)
        {   
            base.OnModelCreating(builder);
            builder.HasDefaultSchema("AssetsCRM");
            builder.ApplyConfiguration(new AssetConfiguration());
            builder.ApplyConfiguration(new AssetProjectConfiguration());
            builder.ApplyConfiguration(new CompanyConfiguration());
            builder.ApplyConfiguration(new StudyConfigurations());
            builder.ApplyConfiguration(new OrderAssetsConfigurations());

        }
    }
}
