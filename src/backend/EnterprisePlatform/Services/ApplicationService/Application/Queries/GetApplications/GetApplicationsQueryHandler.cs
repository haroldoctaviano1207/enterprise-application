using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EP.ApplicationService.Application.Queries.GetApplications
{
    public sealed class GetApplicationsQueryHandler
    : IRequestHandler<GetApplicationsQuery, ApplicationsListDto>
    {
        private readonly IApplicationReadModel _readModel;

        public GetApplicationsQueryHandler(IApplicationReadModel readModel)
        {
            _readModel = readModel;
        }

        public async Task<ApplicationsListDto> Handle(
            GetApplicationsQuery request,
            CancellationToken cancellationToken)
        {
            return await _readModel.GetApplicationsAsync(
                request.StatusFilter,
                request.Page,
                request.PageSize,
                cancellationToken);
        }
    }
}
