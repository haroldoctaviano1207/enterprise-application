using EP.BuildingBlocks.Domain.Entities;

namespace EP.BuildingBlocks.Domain.Interfaces
{
    public interface INotificationRepository
    {
        Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<IReadOnlyList<Notification>> GetByCorrelationIdAsync(Guid correlationId, CancellationToken ct = default);
        Task AddAsync(Notification notification, CancellationToken ct = default);
        Task UpdateAsync(Notification notification, CancellationToken ct = default);
    }
}
