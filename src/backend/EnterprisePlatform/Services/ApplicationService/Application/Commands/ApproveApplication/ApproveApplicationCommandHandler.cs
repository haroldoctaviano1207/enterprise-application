using EP.BuildingBlocks.Domain;
using MediatR;
using ASDomainAggregate = EP.ApplicationService.Domain.Agregates;


namespace EP.ApplicationService.Application.Commands.ApproveApplication
{
    public sealed class ApproveApplicationCommandHandler
        : IRequestHandler<ApproveApplicationCommand, ApproveApplicationResult>
    {
        private readonly IEventStoreRepository<ASDomainAggregate.Application> _repository;

        public ApproveApplicationCommandHandler(IEventStoreRepository<ASDomainAggregate.Application> repository)
        {
            _repository = repository;
        }

        public async Task<ApproveApplicationResult> Handle(
            ApproveApplicationCommand request,
            CancellationToken cancellationToken)
        {
            var application = await _repository.LoadAsync(request.ApplicationId, cancellationToken);

            application.Approve(request.ApprovedBy);

            await _repository.SaveAsync(application, cancellationToken);

            return new ApproveApplicationResult
            {
                Id = application.Id,
                Status = application.Status.ToString()
            };
        }
    }
}
