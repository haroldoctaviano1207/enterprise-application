using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.ApplicationService.Application.Queries.GetApplication
{
    public sealed record ApplicationDto
    {
        public required Guid Id { get; init; }
        public required string ApplicantName { get; init; }
        public required string ApplicationType { get; init; }
        public required string Status { get; init; }
        public required int Version { get; init; }
        public required DateTime CreatedAt { get; init; }
        public DateTime? SubmittedAt { get; init; }
        public string? SubmittedBy { get; init; }
        public string? ReviewerId { get; init; }
        public string? ApprovedBy { get; init; }
        public string? RejectedBy { get; init; }
        public string? RejectionReason { get; init; }
    }
}
