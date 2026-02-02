using PropertyCrm.Domain.Entities;
using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PropertyCrm.Infrastructure.Configurations
{
    public class OwnerConfigurations : AuditableEntityConfiguration<Owner>
    {
        public override void Configure(EntityTypeBuilder<Owner> entity)
        {
            base.Configure(entity);

            entity.OwnsLocalizedString(o => o.Name, 150);

            entity.Property(o => o.Budget)
                .HasPrecision(18, 2);

            entity.HasMany(x=> x.Properities)
                .WithOne(x=> x.Owner)
                .HasForeignKey(x=> x.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
