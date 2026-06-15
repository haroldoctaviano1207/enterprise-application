using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.BuildingBlocks.Infrastructure.EventStore
{
    public sealed record EventMetadata
    {
        public required string TriggeredBy { get; init; }
        public Guid CorrelationId { get; init; } = Guid.NewGuid();
        public Guid? CausationId { get; init; }
    }
}
