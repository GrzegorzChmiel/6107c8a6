using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VipCredoMetric.Domain.Models;
using VipCredoMetric.Infrastructure.Identity;

namespace VipCredoMetric.Infrastructure.Persistence;

public class VipCredoMetricDbContext(DbContextOptions<VipCredoMetricDbContext> options)
   : IdentityDbContext<ApplicationUser>(options)
{
   public DbSet<Company> Companies => Set<Company>();
   public DbSet<Person> Persons => Set<Person>();
   public DbSet<Participant> Participants => Set<Participant>();
   public DbSet<Address> Addresses => Set<Address>();
   public DbSet<FinancialData> FinancialData => Set<FinancialData>();

   protected override void OnModelCreating(ModelBuilder builder)
   {
      base.OnModelCreating(builder);
      builder.ApplyConfigurationsFromAssembly(typeof(VipCredoMetricDbContext).Assembly);
   }
}
