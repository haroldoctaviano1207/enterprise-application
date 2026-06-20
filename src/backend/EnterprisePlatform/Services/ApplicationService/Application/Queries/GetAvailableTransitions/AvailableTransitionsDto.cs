using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.ApplicationService.Application.Queries.GetAvailableTransitions
{
    public sealed record AvailableTransitionsDto
    {
        public required Guid ApplicationId { get; init; }
        public required string CurrentStatus { get; init; }
        public required bool IsTerminal { get; init; }
        public required IReadOnlyList<TransitionDto> AvailableActions { get; init; }
    }

    public sealed record TransitionDto
    {
        public required string Action { get; init; }
        public required string TargetStatus { get; init; }
        public string? RequiredRole { get; init; }
    }
}
