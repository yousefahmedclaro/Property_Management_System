using AssetsCrm.Domain.Entities;
using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssetsCrm.Infrastructure.Configurations
{
    public class TagsConfiguration : AuditableEntityConfiguration<Tag>
    {
        public override void Configure(EntityTypeBuilder<Tag> entity)
        {
            base.Configure(entity);

            entity.OwnsLocalizedString(c => c.Name, 150);

        }
    }
}
