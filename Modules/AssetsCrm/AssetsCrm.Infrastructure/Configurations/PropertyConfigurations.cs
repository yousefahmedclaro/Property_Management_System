using System;
using System.Collections.Generic;
using System.Text;
using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssetsCrm.Infrastructure.Configurations
{
    public class PropertyConfigurations : AuditableEntityConfiguration<Property>
    {
        public override void Configure(EntityTypeBuilder<Property> entity)
        {

        }
    }
}
