using EP.BuildingBlocks.Application.Auth;
using EP.BuildingBlocks.Domain;
using EP.BuildingBlocks.Infrastructure.Auth;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace EP.BuildingBlocks.Infrastructure.EventStore
{

    public class EventStoreRepository<T> : IEventStoreRepository<T> where T : AggregateRoot
    {
        private readonly EventStoreDbContext _context;
        private readonly IEventSerializer _serializer;
        private readonly IEventDispatcher _dispatcher;
        private readonly ICurrentUser _currentUser;

        public EventStoreRepository(
            EventStoreDbContext context,
            IEventSerializer serializer,
            IEventDispatcher dispatcher,
            ICurrentUser currentUser)
        {
            _context = context;
            _serializer = serializer;
            _dispatcher = dispatcher;
            _currentUser = currentUser;
        }

        public async Task<T> LoadAsync(Guid aggregateId, CancellationToken ct = default)
        {
            var storedEvents = await _context.Events
                .Where(e => e.StreamId == aggregateId)
                .OrderBy(e => e.Version)
                .ToListAsync(ct);

            if (storedEvents.Count == 0)
                throw new InvalidOperationException($"Aggregate {aggregateId} not found.");

            var aggregate = CreateEmptyAggregate();

            var domainEvents = storedEvents
                .Select(e => _serializer.Deserialize(e.Data, e.EventType))
                .ToList();

            aggregate.ReplayEvents(domainEvents);

            return aggregate;
        }

        public async Task SaveAsync(T aggregate, CancellationToken ct = default)
        {
            var uncommittedEvents = aggregate.GetUncommittedEvents();

            if (uncommittedEvents.Count == 0)
                return;

            var currentVersion = aggregate.Version;

            var storedEvents = uncommittedEvents.Select((e, index) => new StoredEvent
            {
                StreamId = aggregate.Id,
                Version = currentVersion + index + 1,
                EventType = e.EventType,
                Data = _serializer.Serialize(e),
                Metadata = _serializer.SerializeMetadata(new EventMetadata
                {
                    TriggeredBy = _currentUser.Username
                }),
                Timestamp = DateTime.UtcNow
            }).ToList();

            await _context.Events.AddRangeAsync(storedEvents, ct);

            try
            {
                await _context.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (IsConcurrencyViolation(ex))
            {
                throw new ConcurrencyException(aggregate.Id, ex);
            }

            await _dispatcher.DispatchAsync(uncommittedEvents, ct);

            aggregate.ClearUncommittedEvents();
        }

        public async Task<bool> ExistsAsync(Guid aggregateId, CancellationToken ct = default)
        {
            return await _context.Events
                .AnyAsync(e => e.StreamId == aggregateId, ct);
        }

        private static T CreateEmptyAggregate()
        {
            return (T)Activator.CreateInstance(typeof(T), nonPublic: true)!;
        }

        private static bool IsConcurrencyViolation(DbUpdateException ex)
        {
            return ex.InnerException?.Message.Contains("IX_EventStore_StreamId_Version") == true
                || ex.InnerException?.Message.Contains("duplicate key") == true;
        }
    }
}