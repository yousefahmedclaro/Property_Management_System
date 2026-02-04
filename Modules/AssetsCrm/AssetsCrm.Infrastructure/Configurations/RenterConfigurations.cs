using PropertyCrm.Domain.Entities;
using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PropertyCrm.Infrastructure.Configurations
{
    public class RenterConfigurations : AuditableEntityConfiguration<Renter>
    {
        public override void Configure(EntityTypeBuilder<Renter> entity)
        {
            base.Configure(entity);

            entity.Property(o => o.Budget)
                .HasPrecision(18, 2);
        }
    }
}
