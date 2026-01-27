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
            IPropertyCrmDbContext
    {
        public DbSet<Property> Property => Set<Property>();

        public DbSet<Owner> Owner => Set<Owner>();

        public DbSet<Renter> Renter => Set<Renter>();

        public DbSet<Contracts> Contracts => Set<Contracts>();

        protected override void OnModelCreating(ModelBuilder builder)
        {   
            base.OnModelCreating(builder);
            builder.HasDefaultSchema("AssetsCRM");
            builder.ApplyConfiguration(new OwnerConfigurations());
            builder.ApplyConfiguration(new RenterConfigurations());
            builder.ApplyConfiguration(new ContractConfigurations());
            builder.ApplyConfiguration(new PropertyConfigurations());

        }
    }
}
