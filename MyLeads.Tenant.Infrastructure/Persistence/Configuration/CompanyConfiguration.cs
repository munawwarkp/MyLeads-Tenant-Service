using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyLeads.Tenant.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Tenant.Infrastructure.Persistence.Configuration
{
    public class CompanyConfiguration: IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.IdempotencyKey)
                .IsRequired();

            builder.HasIndex(x => x.IdempotencyKey)
                .IsUnique();
        }

    }
}
