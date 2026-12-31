using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VipCredoMetric.Domain.Models;

namespace VipCredoMetric.Infrastructure.Persistence.Configurations;

internal sealed class ParticipantConfiguration : AuditableConfiguration<Participant>
{
   public override void Configure(EntityTypeBuilder<Participant> builder)
   {
      base.Configure(builder);

      builder.Property(p => p.OwnershipPercentage).HasPrecision(5, 2);

      builder.HasOne(p => p.Company)
         .WithMany(c => c.Participants)
         .HasForeignKey(p => p.CompanyId)
         .OnDelete(DeleteBehavior.Cascade);

      // A person cannot be deleted while they still take part in a company.
      builder.HasOne(p => p.Person)
         .WithMany(p => p.Participants)
         .HasForeignKey(p => p.PersonId)
         .OnDelete(DeleteBehavior.Restrict);

      builder.ToTable(t => t.HasCheckConstraint(
         "CK_Participants_OwnershipPercentage",
         "[OwnershipPercentage] BETWEEN 0 AND 100"));
   }
}
