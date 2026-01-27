using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssetsCrm.Infrastructure.Configurations
{
    public class CompanyConfiguration : AuditableEntityConfiguration<Company>
    {
        public override void Configure(EntityTypeBuilder<Company> entity)
        {
            base.Configure(entity);

            //entity.OwnsMany(c => c.Tags, builder => builder.ToJson());

            entity.OwnsLocalizedString(c => c.Name, 1500);

            entity.Property(c => c.PhoneNumber).HasMaxLength(20);

            entity.Property(c => c.Mail).HasMaxLength(100);

            entity.Property(c => c.TaxNumber).HasMaxLength(100);

            entity.Property(c => c.TaxCard).HasMaxLength(100);

            entity.Property(c => c.CommercialRegister).HasMaxLength(100);

            entity.Property(c => c.Logo).HasMaxLength(100);

            entity.HasMany(c => c.Projects)
                .WithOne(p => p.Company)
                .HasForeignKey(p => p.CompanyId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasMany(c => c.Assets)
                .WithOne(a => a.Company)
                .HasForeignKey(a => a.CompanyId)
                .OnDelete(DeleteBehavior.NoAction);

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
