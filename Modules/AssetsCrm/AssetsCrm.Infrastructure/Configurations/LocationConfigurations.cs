using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Infrastructure.Configurations
{
    public class LocationConfigurations : AuditableEntityConfiguration<Location>
    {
        public override void Configure(EntityTypeBuilder<Location> entity)
        {
            entity.OwnsLocalizedString(x => x.Name);

            entity.HasOne(l => l.ParentLocation)
                .WithMany(l => l.ChildLocations)
                .HasForeignKey(l => l.ParentLocationId)
                .OnDelete(DeleteBehavior.Restrict);

            base.Configure(entity);
        }
    }
}
