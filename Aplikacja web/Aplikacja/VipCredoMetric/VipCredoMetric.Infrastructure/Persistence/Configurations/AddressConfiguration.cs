using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VipCredoMetric.Domain.Models;

namespace VipCredoMetric.Infrastructure.Persistence.Configurations;

internal sealed class AddressConfiguration : AuditableConfiguration<Address>
{
   public override void Configure(EntityTypeBuilder<Address> builder)
   {
      base.Configure(builder);

      builder.Property(a => a.Country).HasMaxLength(100);
      builder.Property(a => a.City).HasMaxLength(100);
      builder.Property(a => a.PostalCode).HasMaxLength(10);
      builder.Property(a => a.Street).HasMaxLength(150);
      builder.Property(a => a.HouseNumber).HasMaxLength(20);
      builder.Property(a => a.ApartmentNumber).HasMaxLength(20);

      builder.HasOne(a => a.Company)
         .WithMany(c => c.Addresses)
         .HasForeignKey(a => a.CompanyId)
         .OnDelete(DeleteBehavior.Cascade);

      builder.HasOne(a => a.Person)
         .WithMany(p => p.Addresses)
         .HasForeignKey(a => a.PersonId)
         .OnDelete(DeleteBehavior.Cascade);

      // An address belongs to exactly one owner: a company or a person.
      builder.ToTable(t => t.HasCheckConstraint(
         "CK_Addresses_SingleOwner",
         "([CompanyId] IS NULL AND [PersonId] IS NOT NULL) OR ([CompanyId] IS NOT NULL AND [PersonId] IS NULL)"));

      // Only one company can use a physical address; virtual offices can be shared.
      builder.HasIndex(a => new { a.Country, a.City, a.PostalCode, a.Street, a.HouseNumber, a.ApartmentNumber })
         .IsUnique()
         .HasDatabaseName("UX_Addresses_CompanyAddress")
         .HasFilter("[CompanyId] IS NOT NULL AND [IsVirtual] = 0");
   }
}
