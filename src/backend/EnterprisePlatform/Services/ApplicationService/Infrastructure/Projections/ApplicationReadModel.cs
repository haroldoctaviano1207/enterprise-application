using EP.ApplicationService.Application.Queries.GetApplications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.ApplicationService.Infrastructure.Projections
{
    public sealed class ApplicationReadModel : IApplicationReadModel
    {
        private readonly ProjectionDbContext _context;

        public ApplicationReadModel(ProjectionDbContext context)
        {
            _context = context;
        }

        public async Task<ApplicationsListDto> GetApplicationsAsync(
            string? statusFilter, int page, int pageSize, CancellationToken ct = default)
        {
            var query = _context.ApplicationSummaries.AsQueryable();

            if (!string.IsNullOrWhiteSpace(statusFilter))
                query = query.Where(a => a.Status == statusFilter);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(a => a.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new ApplicationSummaryDto
                {
                    Id = a.Id,
                    ApplicantName = a.ApplicantName,
                    ApplicationType = a.ApplicationType,
                    Status = a.Status,
                    CreatedAt = a.CreatedAt,
                    SubmittedAt = a.SubmittedAt
                })
                .ToListAsync(ct);

            return new ApplicationsListDto
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }
    }
}
