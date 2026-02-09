using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Infrastructure.Configurations
{
    public class RentalDurationConfigurations : AuditableEntityConfiguration<RentalDuration>
    {
        public override void Configure(EntityTypeBuilder<RentalDuration> entity)
        {
            base.Configure(entity);

            entity.Property(x => x.Name).HasMaxLength(100);

            entity.HasMany(x => x.Contracts)
                .WithOne(x => x.RentalDuration)
                .HasForeignKey(x => x.RentalDurationId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
