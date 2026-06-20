using EP.ApplicationService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.ApplicationService.Domain.Workflow
{
    public sealed record Transition(
        ApplicationStatus From,
        ApplicationStatus To,
        string Action,
        string? RequiredRole);
}
