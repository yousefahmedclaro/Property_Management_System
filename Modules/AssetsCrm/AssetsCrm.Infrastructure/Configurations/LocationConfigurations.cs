using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Infrastructure.Configurations
{
    public class LocationConfigurations : AuditableEntityConfiguration<Location>
    {
        public override void Configure(EntityTypeBuilder<Location> entity)
        {
            entity.OwnsLocalizedString(x => x.Name);            

            base.Configure(entity);
        }
    }
}
