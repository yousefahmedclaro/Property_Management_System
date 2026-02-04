using System;
using System.Collections.Generic;
using System.Text;
using Claro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Infrastructure.Configurations
{
    public class CatrgoryConfigurations : AuditableEntityConfiguration<Category>
    {
        public override void Configure(EntityTypeBuilder<Category> entity)
        {
            base.Configure(entity);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);
        }
    }
}
