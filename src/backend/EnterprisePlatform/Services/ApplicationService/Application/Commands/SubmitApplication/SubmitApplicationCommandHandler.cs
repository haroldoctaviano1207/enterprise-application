using EP.BuildingBlocks.Domain;
using MediatR;
using ASDomainAggregate = EP.ApplicationService.Domain.Agregates;

namespace EP.ApplicationService.Application.Commands.SubmitApplication
{
    public sealed class SubmitApplicationCommandHandler
        : IRequestHandler<SubmitApplicationCommand, SubmitApplicationResult>
    {
        private readonly IEventStoreRepository<ASDomainAggregate.Application> _repository;

        public SubmitApplicationCommandHandler(IEventStoreRepository<ASDomainAggregate.Application> repository)
        {
            _repository = repository;
        }

        public async Task<SubmitApplicationResult> Handle(
            SubmitApplicationCommand request,
            CancellationToken cancellationToken)
        {
            var application = await _repository.LoadAsync(request.ApplicationId, cancellationToken);

            application.Submit(request.SubmittedBy);

            await _repository.SaveAsync(application, cancellationToken);

            return new SubmitApplicationResult
            {
                Id = application.Id,
                Status = application.Status.ToString()
            };
        }
    }
}
