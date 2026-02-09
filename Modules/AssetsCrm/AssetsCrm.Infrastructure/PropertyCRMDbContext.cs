using PropertyCrm.Application;
using PropertyCrm.Domain.Entities;
using Claro.Application;
using Claro.Application.Common.Interfaces;
using Claro.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using PropertyCrm.Infrastructure.Configurations;

namespace PropertyCrm.Infrastructure
{
    public class PropertyCRMDbContext(
        IApplicationUserService currentUserService,
        IDateTime dateTime,
        DbContextOptions<PropertyCRMDbContext> options,
        IHttpContextAccessor httpContextAccessor)
        : ClaroDbContext<PropertyCRMDbContext>(currentUserService, dateTime, options, httpContextAccessor),
            IPropertyCrmDbContext
    {
        public DbSet<Property> Property => Set<Property>();

        public DbSet<Owner> Owner => Set<Owner>();

        public DbSet<Renter> Renter => Set<Renter>();

        public DbSet<Contracts> Contracts => Set<Contracts>();

        public DbSet<Location> Location => Set<Location>();

        public DbSet<Category> Category => Set<Category>();

        public DbSet<RentalDuration> RentalDuration => Set<RentalDuration>();

        public DbSet<PropertyRentalDuration> PropertyRentalDuration => Set<PropertyRentalDuration>();


        protected override void OnModelCreating(ModelBuilder builder)
        {   
            base.OnModelCreating(builder);
            builder.HasDefaultSchema("PropertyCRM");
            builder.ApplyConfiguration(new OwnerConfigurations());
            builder.ApplyConfiguration(new RenterConfigurations());
            builder.ApplyConfiguration(new ContractConfigurations());
            builder.ApplyConfiguration(new PropertyConfigurations());
            builder.ApplyConfiguration(new LocationConfigurations());
            builder.ApplyConfiguration(new CatrgoryConfigurations());
            builder.ApplyConfiguration(new RentalDurationConfigurations());
            builder.ApplyConfiguration(new PropertyRentalDurationConfiguration());
        }
    }
}
