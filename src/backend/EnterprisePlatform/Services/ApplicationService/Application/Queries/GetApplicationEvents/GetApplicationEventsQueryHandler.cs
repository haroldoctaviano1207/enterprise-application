using MediatR;
using Microsoft.EntityFrameworkCore;
using EP.BuildingBlocks.Infrastructure.EventStore;

namespace EP.ApplicationService.Application.Queries.GetApplicationEvents
{
    public sealed class GetApplicationEventsQueryHandler
        : IRequestHandler<GetApplicationEventsQuery, ApplicationEventsDto>
    {
        private readonly IApplicationEventReadModel _readModel;

        public GetApplicationEventsQueryHandler(IApplicationEventReadModel readModel)
        {
            _readModel = readModel;
        }

        public async Task<ApplicationEventsDto> Handle(
            GetApplicationEventsQuery request,
            CancellationToken cancellationToken)
        {
            return await _readModel.GetEventsAsync(request.ApplicationId, cancellationToken);
        }
    }
}
