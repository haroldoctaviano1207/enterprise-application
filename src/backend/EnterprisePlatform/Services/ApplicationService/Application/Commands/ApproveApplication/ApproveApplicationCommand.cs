using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.ApplicationService.Application.Commands.ApproveApplication
{
    public sealed record ApproveApplicationCommand : IRequest<ApproveApplicationResult>
    {
        public required Guid ApplicationId { get; init; }
        public required string ApprovedBy { get; init; }
    }

    public sealed record ApproveApplicationResult
    {
        public required Guid Id { get; init; }
        public required string Status { get; init; }
    }
}
