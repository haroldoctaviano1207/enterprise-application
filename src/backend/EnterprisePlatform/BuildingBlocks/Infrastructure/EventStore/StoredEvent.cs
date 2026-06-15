using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.BuildingBlocks.Infrastructure.EventStore
{
    public sealed class StoredEvent
    {
        public long Id { get; set; }
        public Guid StreamId { get; set; }
        public int Version { get; set; }
        public string EventType { get; set; } = string.Empty;
        public string Data { get; set; } = string.Empty;
        public string Metadata { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }
}
