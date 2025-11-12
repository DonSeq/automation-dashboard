using Microsoft.EntityFrameworkCore;
using Dashboard.Entities;

namespace Dashboard.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<TestCase> Tests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder
                .Entity<TestCase>()
                .Property(tc => tc.TestResult)
                .HasConversion<string>();

            modelBuilder.Entity<TestCase>()
            .Property(t => t.CreatedAt)
            .HasColumnType("timestamptz")
            .HasDefaultValueSql("NOW()")
            .ValueGeneratedOnAdd();
        }
    }
}
