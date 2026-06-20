using Microsoft.EntityFrameworkCore;

namespace EP.ApplicationService.Infrastructure.Projections
{
    public class ProjectionDbContext : DbContext
    {
        public DbSet<ApplicationSummary> ApplicationSummaries => Set<ApplicationSummary>();

        public ProjectionDbContext(DbContextOptions<ProjectionDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ApplicationSummary>(entity =>
            {
                entity.ToTable("ApplicationSummaries");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.ApplicantName).HasMaxLength(200).IsRequired();
                entity.Property(e => e.ApplicationType).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

                entity.HasIndex(e => e.Status).HasDatabaseName("IX_ApplicationSummaries_Status");
                entity.HasIndex(e => e.ApplicantName).HasDatabaseName("IX_ApplicationSummaries_ApplicantName");
            });
        }
    }
}
