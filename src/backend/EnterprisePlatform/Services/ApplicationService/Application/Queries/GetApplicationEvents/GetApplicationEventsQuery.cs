using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.ApplicationService.Application.Queries.GetApplicationEvents
{
    public sealed record GetApplicationEventsQuery : IRequest<ApplicationEventsDto>
    {
        public required Guid ApplicationId { get; init; }
    }
}
