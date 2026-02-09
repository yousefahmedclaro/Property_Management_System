using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Infrastructure.Configurations
{
    public class PropertyRentalDurationConfiguration : AuditableEntityConfiguration<PropertyRentalDuration>
    {
        public override void Configure(EntityTypeBuilder<PropertyRentalDuration> entity)
        {
            base.Configure(entity);

            entity.HasIndex(key => new { key.PropertyId, key.RentalDurationId}).IsUnique();

            entity.HasOne(x => x.Property)
                .WithMany(x => x.AllowedRentalDurations)
                .HasForeignKey(x => x.PropertyId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(x => x.RentalDuration)
                .WithMany(x => x.Properties)
                .HasForeignKey(x => x.RentalDurationId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
