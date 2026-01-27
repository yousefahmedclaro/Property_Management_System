using System;
using System.Collections.Generic;
using System.Text;
using AssetsCrm.Domain.Entities;
using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssetsCrm.Infrastructure.Configurations
{
    public class OwnerConfigurations : AuditableEntityConfiguration<Owner>
    {
        public override void Configure(EntityTypeBuilder<Owner> entity)
        {
            base.Configure(entity);

            entity.OwnsLocalizedString(o => o.Name, 150);

            entity.HasMany(x=> x.Properities)
                .WithOne(x=> x.Owner)
                .HasForeignKey(x=> x.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
