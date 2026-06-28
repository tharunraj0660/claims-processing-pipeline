using Microsoft.EntityFrameworkCore;

namespace claims_api.Infrastructure.Dbcontext
{
    public class ClaimsDbContext : DbContext
    {
        public ClaimsDbContext(DbContextOptions options ) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // This forces SQL Server to store decimals with up to 18 digits and 2 decimal places
            modelBuilder.Entity<Domain.Entites.Claim>()
                .Property(c => c.EstimatedAmount)
                .HasColumnType("decimal(18,2)");
        }


        public DbSet<Domain.Entites.Claim> Claims { get; set; }
    }
}
