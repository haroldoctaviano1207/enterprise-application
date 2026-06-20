using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.ApplicationService.Application.Queries.GetApplicationEvents
{
    public interface IApplicationEventReadModel
    {
        Task<ApplicationEventsDto> GetEventsAsync(Guid applicationId, CancellationToken ct = default);
    }
}
