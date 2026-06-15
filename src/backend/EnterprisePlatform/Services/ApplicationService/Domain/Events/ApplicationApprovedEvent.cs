using EP.BuildingBlocks.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.ApplicationService.Domain.Events
{
    public sealed record ApplicationApprovedEvent : DomainEvent
    {
        public override string EventType => "ApplicationApproved";
        public required Guid ApplicationId { get; init; }
        public required string ApprovedBy { get; init; }
        public required DateTime ApprovedAt { get; init; }
    }
}
