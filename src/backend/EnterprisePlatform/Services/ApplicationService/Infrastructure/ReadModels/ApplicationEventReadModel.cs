using EP.ApplicationService.Application.Queries.GetApplicationEvents;
using EP.BuildingBlocks.Infrastructure.EventStore;
using Microsoft.EntityFrameworkCore;

namespace EP.ApplicationService.Infrastructure.ReadModels
{
    public sealed class ApplicationEventReadModel : IApplicationEventReadModel
    {
        private readonly EventStoreDbContext _context;
        private readonly IEventSerializer _serializer;

        public ApplicationEventReadModel(EventStoreDbContext context, IEventSerializer serializer)
        {
            _context = context;
            _serializer = serializer;
        }

        public async Task<ApplicationEventsDto> GetEventsAsync(Guid applicationId, CancellationToken ct = default)
        {
            var storedEvents = await _context.Events
                .Where(e => e.StreamId == applicationId)
                .OrderBy(e => e.Version)
                .ToListAsync(ct);

            var events = storedEvents.Select(e => new ApplicationEventDto
            {
                Version = e.Version,
                EventType = e.EventType,
                OccurredOn = e.Timestamp,
                Data = _serializer.Deserialize(e.Data, e.EventType)
            }).ToList();

            return new ApplicationEventsDto
            {
                ApplicationId = applicationId,
                Events = events
            };
        }
    }
}
