using EP.BuildingBlocks.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.ApplicationService.Domain.Events
{
    public sealed record ApplicationRejectedEvent : DomainEvent
    {
        public override string EventType => "ApplicationRejected";
        public required Guid ApplicationId { get; init; }
        public required string RejectedBy { get; init; }
        public required string Reason { get; init; }
        public required DateTime RejectedAt { get; init; }
    }
}
