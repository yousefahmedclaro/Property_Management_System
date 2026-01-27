using System;
using System.Collections.Generic;
using System.Text;
using AssetsCrm.Domain.Entities;
using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssetsCrm.Infrastructure.Configurations
{
    public class RenterConfigurations : AuditableEntityConfiguration<Renter>
    {
        public override void Configure(EntityTypeBuilder<Renter> entity)
        {
            base.Configure(entity);

            entity.OwnsLocalizedString(o => o.Name, 150);
        }

    }
}
