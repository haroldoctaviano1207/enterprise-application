using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.BuildingBlocks.Domain.IntegrationEvents
{
    public sealed record ApplicationSubmittedIntegrationEvent : IIntegrationEvent
    {
        public Guid EventId { get; init; } = Guid.NewGuid();
        public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
        public string EventType => "ApplicationSubmitted";

        public required Guid ApplicationId { get; init; }
        public required string ApplicantName { get; init; }
        public required string ApplicationType { get; init; }
        public required string SubmittedBy { get; init; }
    }
}
