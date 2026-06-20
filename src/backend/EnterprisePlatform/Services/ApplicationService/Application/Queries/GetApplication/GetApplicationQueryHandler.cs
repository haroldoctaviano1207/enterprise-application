using EP.BuildingBlocks.Domain;
using MediatR;
using ASDomainAggregate = EP.ApplicationService.Domain.Agregates;

namespace EP.ApplicationService.Application.Queries.GetApplication
{
    public sealed class GetApplicationQueryHandler
        : IRequestHandler<GetApplicationQuery, ApplicationDto?>
    {
        private readonly IEventStoreRepository<ASDomainAggregate.Application> _repository;

        public GetApplicationQueryHandler(IEventStoreRepository<ASDomainAggregate.Application> repository)
        {
            _repository = repository;
        }

        public async Task<ApplicationDto?> Handle(
            GetApplicationQuery request,
            CancellationToken cancellationToken)
        {
            var exists = await _repository.ExistsAsync(request.ApplicationId, cancellationToken);
            if (!exists)
                return null;

            var application = await _repository.LoadAsync(request.ApplicationId, cancellationToken);

            return new ApplicationDto
            {
                Id = application.Id,
                ApplicantName = application.ApplicantName,
                ApplicationType = application.ApplicationType,
                Status = application.Status.ToString(),
                Version = application.Version,
                CreatedAt = application.CreatedAt,
                SubmittedAt = application.SubmittedAt,
                SubmittedBy = application.SubmittedBy,
                ReviewerId = application.ReviewerId,
                ApprovedBy = application.ApprovedBy,
                RejectedBy = application.RejectedBy,
                RejectionReason = application.RejectionReason
            };
        }
    }
}
