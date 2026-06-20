using EP.BuildingBlocks.Domain.IntegrationEvents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.BuildingBlocks.Infrastructure.Messaging
{
    public interface IMessagePublisher
    {
        Task PublishAsync<T>(T @event, CancellationToken ct = default) where T : IIntegrationEvent;
    }
}
