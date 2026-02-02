using PropertyCrm.Domain.Entities;
using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PropertyCrm.Infrastructure.Configurations
{
    public class PropertyConfigurations : AuditableEntityConfiguration<Property>
    {
        public override void Configure(EntityTypeBuilder<Property> entity)
        {
            base.Configure(entity);

            entity.Property(x => x.Price).HasPrecision(18, 2);
        }
    }
}
