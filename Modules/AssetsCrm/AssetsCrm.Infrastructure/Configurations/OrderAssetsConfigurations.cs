using AssetsCrm.Domain.Entities;
using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssetsCrm.Infrastructure.Configurations
{
    public class OrderAssetsConfigurations : AuditableEntityConfiguration<OrderAssets>
    {
        public override void Configure(EntityTypeBuilder<OrderAssets> entity)
        {
            base.Configure(entity);

            entity.HasIndex(key => new { key.AssetId, key.AssetProjectId }).IsUnique();

            entity.HasOne(oa => oa.Asset)
                .WithMany(a => a.OrderAssets)
                .HasForeignKey(oa => oa.AssetId)
                .OnDelete(DeleteBehavior.NoAction); 


            entity.HasOne(oa => oa.AssetProject)
                .WithMany(ap => ap.OrderAssets)
                .HasForeignKey(oa => oa.AssetProjectId)
                .OnDelete(DeleteBehavior.NoAction);



        }
    }
}
