using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.BuildingBlocks.Domain
{
    public interface IEventStoreRepository<T> where T : AggregateRoot
    {
        Task<T> LoadAsync(Guid aggregateId, CancellationToken ct = default);
        Task SaveAsync(T aggregate, CancellationToken ct = default);
        Task<bool> ExistsAsync(Guid aggregateId, CancellationToken ct = default);
    }
}
