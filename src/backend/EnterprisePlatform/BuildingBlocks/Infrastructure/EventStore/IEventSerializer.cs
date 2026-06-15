using EP.BuildingBlocks.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.BuildingBlocks.Infrastructure.EventStore
{
    public interface IEventSerializer
    {
        string Serialize(IDomainEvent @event);
        IDomainEvent Deserialize(string data, string eventType);
        string SerializeMetadata(EventMetadata metadata);
        EventMetadata DeserializeMetadata(string data);
    }
}
