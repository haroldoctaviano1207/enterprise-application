using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.BuildingBlocks.Domain
{
    public interface IEventDispatcher
    {
        Task DispatchAsync(IReadOnlyList<IDomainEvent> events, CancellationToken ct = default);
    }
}
