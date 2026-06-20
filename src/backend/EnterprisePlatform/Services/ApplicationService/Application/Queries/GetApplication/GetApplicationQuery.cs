using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.ApplicationService.Application.Queries.GetApplication
{

    public sealed record GetApplicationQuery : IRequest<ApplicationDto?>
    {
        public required Guid ApplicationId { get; init; }
    }
}
