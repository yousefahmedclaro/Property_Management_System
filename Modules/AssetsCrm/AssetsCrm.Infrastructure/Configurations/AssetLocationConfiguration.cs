using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssetsCrm.Infrastructure.Configurations
{
    public class AssetLocationConfiguration : AuditableEntityConfiguration<AssetLocation>
    {
        public override void Configure(EntityTypeBuilder<AssetLocation> entity)
        {
            base.Configure(entity);

            //entity.OwnsMany(c => c.Tags, builder => builder.ToJson());

            entity.OwnsLocalizedString(c => c.Name, 150);

            entity.OwnsMany(a => a.Tags, tag =>
            {
                tag.ToJson();

                tag.Property(t => t.Id);

                tag.Property(t => t.Category);

                tag.OwnsLocalizedString(c => c.Name, 150);

            });

        }
    }
}
