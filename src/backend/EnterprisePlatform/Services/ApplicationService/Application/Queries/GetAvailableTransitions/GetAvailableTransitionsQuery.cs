using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.ApplicationService.Application.Queries.GetAvailableTransitions
{
    public sealed record GetAvailableTransitionsQuery : IRequest<AvailableTransitionsDto>
    {
        public required Guid ApplicationId { get; init; }
    }
}
