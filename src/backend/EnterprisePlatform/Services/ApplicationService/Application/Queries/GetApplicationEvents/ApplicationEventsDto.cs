using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.ApplicationService.Application.Queries.GetApplicationEvents
{
    public sealed record ApplicationEventsDto
    {
        public required Guid ApplicationId { get; init; }
        public required IReadOnlyList<ApplicationEventDto> Events { get; init; }
    }

    public sealed record ApplicationEventDto
    {
        public required int Version { get; init; }
        public required string EventType { get; init; }
        public required DateTime OccurredOn { get; init; }
        public required object Data { get; init; }
    }
}
