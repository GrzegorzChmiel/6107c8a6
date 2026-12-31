using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VipCredoMetric.Domain.Models;

namespace VipCredoMetric.Infrastructure.Persistence.Configurations;

internal abstract class AuditableConfiguration<TEntity> : IEntityTypeConfiguration<TEntity> where TEntity : Auditable
{
   // Matches the length of AspNetUsers.Id.
   private const int UserIdLength = 450;

   public virtual void Configure(EntityTypeBuilder<TEntity> builder)
   {
      builder.Property(e => e.CreatedById).HasMaxLength(UserIdLength);
      builder.Property(e => e.ModifiedById).HasMaxLength(UserIdLength);
   }
}
