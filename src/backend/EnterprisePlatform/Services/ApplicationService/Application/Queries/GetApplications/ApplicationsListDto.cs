using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.ApplicationService.Application.Queries.GetApplications
{
    public sealed record ApplicationsListDto
    {
        public required IReadOnlyList<ApplicationSummaryDto> Items { get; init; }
        public required int TotalCount { get; init; }
        public required int Page { get; init; }
        public required int PageSize { get; init; }
    }

    public sealed record ApplicationSummaryDto
    {
        public required Guid Id { get; init; }
        public required string ApplicantName { get; init; }
        public required string ApplicationType { get; init; }
        public required string Status { get; init; }
        public required DateTime CreatedAt { get; init; }
        public DateTime? SubmittedAt { get; init; }
    }
}
