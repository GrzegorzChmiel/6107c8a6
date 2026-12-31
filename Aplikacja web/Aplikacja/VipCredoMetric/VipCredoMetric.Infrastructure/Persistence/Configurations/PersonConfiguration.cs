using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VipCredoMetric.Domain.Models;

namespace VipCredoMetric.Infrastructure.Persistence.Configurations;

internal sealed class PersonConfiguration : AuditableConfiguration<Person>
{
   public override void Configure(EntityTypeBuilder<Person> builder)
   {
      base.Configure(builder);

      builder.Property(p => p.FirstName).HasMaxLength(100);
      builder.Property(p => p.LastName).HasMaxLength(100);
      builder.Property(p => p.PeselNumber).HasMaxLength(11);
      builder.Property(p => p.IdentityCardNumber).HasMaxLength(20);
      builder.Property(p => p.EmailAddress).HasMaxLength(256);
      builder.Property(p => p.PhoneNumber).HasMaxLength(20);

      // For a nullable column the SQL Server provider filters out NULL values.
      builder.HasIndex(p => p.PeselNumber).IsUnique();
   }
}
