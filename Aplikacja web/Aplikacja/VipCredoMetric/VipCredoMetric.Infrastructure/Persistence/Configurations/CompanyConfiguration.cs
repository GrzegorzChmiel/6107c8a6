using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VipCredoMetric.Domain.Models;

namespace VipCredoMetric.Infrastructure.Persistence.Configurations;

internal sealed class CompanyConfiguration : AuditableConfiguration<Company>
{
   public override void Configure(EntityTypeBuilder<Company> builder)
   {
      base.Configure(builder);

      builder.Property(c => c.Name).HasMaxLength(250);
      builder.Property(c => c.Nip).HasMaxLength(10);
      builder.Property(c => c.Regon).HasMaxLength(14);
      builder.Property(c => c.PkdCode).HasMaxLength(6);

      builder.HasIndex(c => c.Nip).IsUnique();
      builder.HasIndex(c => c.Regon).IsUnique();
   }
}
