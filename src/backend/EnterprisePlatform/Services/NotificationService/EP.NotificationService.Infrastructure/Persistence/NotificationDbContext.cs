using EP.BuildingBlocks.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.NotificationService.Infrastructure.Persistence
{
    public class NotificationDbContext : DbContext
    {
        public DbSet<Notification> Notifications => Set<Notification>();

        public NotificationDbContext(DbContextOptions<NotificationDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.ToTable("Notifications");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Recipient).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Subject).HasMaxLength(500).IsRequired();
                entity.Property(e => e.Body).HasColumnType("nvarchar(max)").IsRequired();
                entity.Property(e => e.Channel).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);

                entity.HasIndex(e => e.CorrelationId).HasDatabaseName("IX_Notifications_CorrelationId");
                entity.HasIndex(e => e.Status).HasDatabaseName("IX_Notifications_Status");
            });
        }
    }
}
