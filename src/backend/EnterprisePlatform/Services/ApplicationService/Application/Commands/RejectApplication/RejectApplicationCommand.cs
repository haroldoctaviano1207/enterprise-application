using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.ApplicationService.Application.Commands.RejectApplication
{
    public sealed record RejectApplicationCommand : IRequest<RejectApplicationResult>
    {
        public required Guid ApplicationId { get; init; }
        public required string RejectedBy { get; init; }
        public required string Reason { get; init; }
    }

    public sealed record RejectApplicationResult
    {
        public required Guid Id { get; init; }
        public required string Status { get; init; }
        public required string Reason { get; init; }
    }
}
