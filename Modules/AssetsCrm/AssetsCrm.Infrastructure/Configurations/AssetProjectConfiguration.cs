using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssetsCrm.Infrastructure.Configurations
{
    public class AssetProjectConfiguration : AuditableEntityConfiguration<AssetProject>
    {
        public override void Configure(EntityTypeBuilder<AssetProject> entity)
        {
            base.Configure(entity);

            entity.OwnsLocalizedString(c => c.Name, 1500);

            entity.Property(c => c.Requirements).HasMaxLength(1500);

            entity.Property(c => c.Notes).HasMaxLength(1500);

            entity.Property(c => c.RequestSource).HasMaxLength(500);

            entity.Property(c => c.QuotationWordLink).HasMaxLength(1000);

            entity.Property(c => c.OrderCode).HasMaxLength(100);

            //entity.OwnsMany(c => c.Tags, builder => builder.ToJson());

            entity.OwnsMany(c => c.Status, builder => builder.ToJson());

            entity.HasOne(c => c.Company)
                .WithMany(c => c.Projects)
                .HasForeignKey(c => c.CompanyId)
               .OnDelete(DeleteBehavior.NoAction);

            entity.ToTable("Orders", "AssetsCRM");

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
