using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Infrastructure.Configurations
{
    public class PropertyConfigurations : AuditableEntityConfiguration<Property>
    {
        public override void Configure(EntityTypeBuilder<Property> entity)
        {
            base.Configure(entity);

            entity.Property(x => x.Price)
                .HasPrecision(18, 2);

            entity.HasOne(c => c.Location)
                .WithMany(c => c.Properities)
                .HasForeignKey(c => c.LocationId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(c => c.Category)
                .WithMany(c => c.Properties)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
