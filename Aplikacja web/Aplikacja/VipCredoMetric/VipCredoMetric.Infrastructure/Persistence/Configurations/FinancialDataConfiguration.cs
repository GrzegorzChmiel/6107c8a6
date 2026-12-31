using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VipCredoMetric.Domain.Models;

namespace VipCredoMetric.Infrastructure.Persistence.Configurations;

internal sealed class FinancialDataConfiguration : AuditableConfiguration<FinancialData>
{
   public override void Configure(EntityTypeBuilder<FinancialData> builder)
   {
      base.Configure(builder);

      builder.Property(f => f.AnnualRevenue).HasPrecision(18, 2);
      builder.Property(f => f.AnnualProfitOrLoss).HasPrecision(18, 2);
      builder.Property(f => f.DebtAmount).HasPrecision(18, 2);

      builder.HasOne(f => f.Company)
         .WithOne(c => c.FinancialData)
         .HasForeignKey<FinancialData>(f => f.CompanyId)
         .OnDelete(DeleteBehavior.Cascade);
   }
}
