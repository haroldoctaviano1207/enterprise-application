using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.BuildingBlocks.Infrastructure.EventStore
{
    public sealed class ConcurrencyException : Exception
    {
        public Guid AggregateId { get; }

        public ConcurrencyException(Guid aggregateId, Exception inner)
            : base($"Concurrency conflict on aggregate {aggregateId}. Another operation modified it first.", inner)
        {
            AggregateId = aggregateId;
        }
    }
}
