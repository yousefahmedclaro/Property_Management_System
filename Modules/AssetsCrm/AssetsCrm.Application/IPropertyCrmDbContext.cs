using PropertyCrm.Domain.Entities;
using Claro.Application;
using Microsoft.EntityFrameworkCore;

namespace PropertyCrm.Application
{
    public interface IPropertyCrmDbContext : IClaroDbContext
    {
        public DbSet<Property>  Property { get; }
        public DbSet<Owner> Owner { get; }
        public DbSet<Renter> Renter { get; }
        public DbSet<Contracts> Contracts { get; }

        public DbSet<Location> Location { get; }

        public DbSet<Category> Category { get; }

        public DbSet<RentalDuration> RentalDuration { get; }

        public DbSet<PropertyRentalDuration> PropertyRentalDuration { get; }

    }
}
