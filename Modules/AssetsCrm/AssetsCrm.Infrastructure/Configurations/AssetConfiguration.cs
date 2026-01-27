using AssetsCrm.Domain.Entities;
using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssetsCrm.Infrastructure.Configurations;

public class AssetConfiguration : DomainDrivenEntityConfiguration<Asset>
{
    public override void Configure(EntityTypeBuilder<Asset> entity)
    {
        base.Configure(entity);

        entity.Property(c => c.Code).HasMaxLength(20);

        entity.OwnsLocalizedString(c => c.Name, 150);

        entity.OwnsLocalizedString(c => c.Description, 1500);

        entity.OwnsOne(c => c.PointOnMap, builder => builder.ToJson());

        entity.OwnsMany(c => c.Images, builder => builder.ToJson());

        //entity.OwnsOne(asset => asset.Value, builder => builder.ToJson());

        //entity.OwnsOne(asset => asset.RentalValue, builder => builder.ToJson());

        //entity.OwnsMany(c => c.Values, builder => builder.ToJson());

        entity.OwnsMany(c => c.Comments, builder => builder.ToJson());

        //entity.OwnsMany(c => c.Tags, builder => builder.ToJson());


        entity.HasOne(c => c.Location)
            .WithMany(c => c.Assets)
            .HasForeignKey(c => c.LocationId)
            .OnDelete(DeleteBehavior.NoAction);;

        entity.HasOne(c => c.Project)
            .WithMany(c => c.Assets)
            .HasForeignKey(c => c.ProjectId)
            .OnDelete(DeleteBehavior.NoAction);


        entity.HasOne(c => c.Company)
            .WithMany(c => c.Assets)
            .HasForeignKey(c => c.CompanyId)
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
