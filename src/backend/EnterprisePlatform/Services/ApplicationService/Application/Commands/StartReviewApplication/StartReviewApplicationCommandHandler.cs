using EP.BuildingBlocks.Domain;
using MediatR;
using ASDomainAggregate = EP.ApplicationService.Domain.Agregates;

namespace EP.ApplicationService.Application.Commands.StartReviewApplication
{
    public sealed class StartReviewApplicationCommandHandler
        : IRequestHandler<StartReviewApplicationCommand, StartReviewApplicationResult>
    {
        private readonly IEventStoreRepository<ASDomainAggregate.Application> _repository;

        public StartReviewApplicationCommandHandler(IEventStoreRepository<ASDomainAggregate.Application> repository)
        {
            _repository = repository;
        }

        public async Task<StartReviewApplicationResult> Handle(
            StartReviewApplicationCommand request,
            CancellationToken cancellationToken)
        {
            var application = await _repository.LoadAsync(request.ApplicationId, cancellationToken);

            application.StartReview(request.ReviewerId);

            await _repository.SaveAsync(application, cancellationToken);

            return new StartReviewApplicationResult
            {
                Id = application.Id,
                Status = application.Status.ToString()
            };
        }
    }
}
