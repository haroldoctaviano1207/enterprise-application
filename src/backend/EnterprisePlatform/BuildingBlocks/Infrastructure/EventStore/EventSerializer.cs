using EP.BuildingBlocks.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EP.BuildingBlocks.Infrastructure.EventStore
{
    public sealed class EventSerializer : IEventSerializer
    {
        private readonly Dictionary<string, Type> _eventTypeMap = new();
        private readonly JsonSerializerOptions _jsonOptions;

        public EventSerializer(IEnumerable<Type> eventTypes)
        {
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false
            };

            foreach (var type in eventTypes)
            {
                if (Activator.CreateInstance(type) is IDomainEvent instance)
                {
                    _eventTypeMap[instance.EventType] = type;
                }
            }
        }

        public string Serialize(IDomainEvent @event)
        {
            return JsonSerializer.Serialize(@event, @event.GetType(), _jsonOptions);
        }

        public IDomainEvent Deserialize(string data, string eventType)
        {
            if (!_eventTypeMap.TryGetValue(eventType, out var type))
                throw new InvalidOperationException($"Unknown event type: {eventType}");

            var result = JsonSerializer.Deserialize(data, type, _jsonOptions)
                ?? throw new InvalidOperationException($"Failed to deserialize event: {eventType}");

            return (IDomainEvent)result;
        }

        public string SerializeMetadata(EventMetadata metadata)
        {
            return JsonSerializer.Serialize(metadata, _jsonOptions);
        }

        public EventMetadata DeserializeMetadata(string data)
        {
            return JsonSerializer.Deserialize<EventMetadata>(data, _jsonOptions)
                ?? throw new InvalidOperationException("Failed to deserialize event metadata.");
        }
    }
}
