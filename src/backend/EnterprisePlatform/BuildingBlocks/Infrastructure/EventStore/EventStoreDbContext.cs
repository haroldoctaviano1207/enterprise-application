using Microsoft.EntityFrameworkCore;

namespace EP.BuildingBlocks.Infrastructure.EventStore
{
    public class EventStoreDbContext : DbContext
    {
        public DbSet<StoredEvent> Events => Set<StoredEvent>();

        public EventStoreDbContext(DbContextOptions<EventStoreDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StoredEvent>(entity =>
            {
                entity.ToTable("EventStore");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .UseIdentityColumn();

                entity.Property(e => e.StreamId)
                    .IsRequired();

                entity.Property(e => e.Version)
                    .IsRequired();

                entity.Property(e => e.EventType)
                    .IsRequired()
                    .HasMaxLength(256);

                entity.Property(e => e.Data)
                    .IsRequired()
                    .HasColumnType("nvarchar(max)");

                entity.Property(e => e.Metadata)
                    .IsRequired()
                    .HasColumnType("nvarchar(max)");

                entity.Property(e => e.Timestamp)
                    .IsRequired()
                    .HasColumnType("datetime2");

                // This is the concurrency guard
                entity.HasIndex(e => new { e.StreamId, e.Version })
                    .IsUnique()
                    .HasDatabaseName("IX_EventStore_StreamId_Version");

                // Global ordering index for projections
                entity.HasIndex(e => e.Id)
                    .HasDatabaseName("IX_EventStore_GlobalPosition");
            });
        }
    }
}
