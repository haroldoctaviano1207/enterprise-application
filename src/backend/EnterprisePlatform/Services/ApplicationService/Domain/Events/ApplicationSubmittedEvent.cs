using EP.BuildingBlocks.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.ApplicationService.Domain.Events
{
    public sealed record ApplicationSubmittedEvent : DomainEvent
    {
        public override string EventType => "ApplicationSubmitted";
        public required Guid ApplicationId { get; init; }
        public required DateTime SubmittedAt { get; init; }
        public required string SubmittedBy { get; init; }
    }
}
