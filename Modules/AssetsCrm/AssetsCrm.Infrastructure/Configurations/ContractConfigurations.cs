using System;
using System.Collections.Generic;
using System.Text;
using AssetsCrm.Domain.Entities;
using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssetsCrm.Infrastructure.Configurations
{
    public class ContractConfigurations : AuditableEntityConfiguration<Contracts>
    {
        public override void Configure(EntityTypeBuilder<Contracts> entity)
        {
            base.Configure(entity);

            entity.HasIndex(key => new {key.PropertyId, key.RenterId, key.OwnerId}).IsUnique();

            entity.HasOne(x => x.Owner)
                .WithMany(a => a.Contracts)
                .HasForeignKey(oa => oa.OwnerId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(x => x.Renter)
                .WithMany(a => a.Contracts)
                .HasForeignKey(oa => oa.RenterId)
                .OnDelete(DeleteBehavior.NoAction);


            entity.HasOne(x => x.Property)
                .WithMany(a => a.Contracts)
                .HasForeignKey(oa => oa.PropertyId)
                .OnDelete(DeleteBehavior.NoAction);
        }

    }
}
