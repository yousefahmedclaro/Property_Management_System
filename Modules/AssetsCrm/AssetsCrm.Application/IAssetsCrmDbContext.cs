using AssetsCrm.Domain.Entities;
using Claro.Application;
using Microsoft.EntityFrameworkCore;

namespace AssetsCrm.Application
{
    public interface IAssetsCrmDbContext : IClaroDbContext
    {
        public DbSet<Asset> Assets { get; }
        public DbSet<Company> Companies { get; }
        public DbSet<AssetLocation> Locations { get; }
        public DbSet<AssetProject> Orders { get; }
        public DbSet<Study> Studies { get; }

        public DbSet<OrderAssets> AssetsOrders { get; }

        public DbSet<Tag> Tags { get; }
    }
}
