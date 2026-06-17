using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.ApplicationService.Application.Queries.GetApplications
{
    public interface IApplicationReadModel
    {
        Task<ApplicationsListDto> GetApplicationsAsync(string? statusFilter, int page, int pageSize, CancellationToken ct = default);
    }
}
