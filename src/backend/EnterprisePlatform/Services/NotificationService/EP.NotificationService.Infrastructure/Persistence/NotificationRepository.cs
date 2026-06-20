using EP.BuildingBlocks.Domain.Entities;
using EP.BuildingBlocks.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.NotificationService.Infrastructure.Persistence
{
    public sealed class NotificationRepository : INotificationRepository
    {
        private readonly NotificationDbContext _context;

        public NotificationRepository(NotificationDbContext context)
        {
            _context = context;
        }

        public async Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await _context.Notifications.FindAsync([id], ct);
        }

        public async Task<IReadOnlyList<Notification>> GetByCorrelationIdAsync(Guid correlationId, CancellationToken ct = default)
        {
            return await _context.Notifications
                .Where(n => n.CorrelationId == correlationId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task AddAsync(Notification notification, CancellationToken ct = default)
        {
            await _context.Notifications.AddAsync(notification, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(Notification notification, CancellationToken ct = default)
        {
            _context.Notifications.Update(notification);
            await _context.SaveChangesAsync(ct);
        }
    }
}
