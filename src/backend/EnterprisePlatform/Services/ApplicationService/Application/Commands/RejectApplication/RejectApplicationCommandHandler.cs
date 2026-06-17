using EP.BuildingBlocks.Domain;
using MediatR;
using ASDomainAggregate = EP.ApplicationService.Domain.Agregates;

namespace EP.ApplicationService.Application.Commands.RejectApplication
{
    public sealed class RejectApplicationCommandHandler
        : IRequestHandler<RejectApplicationCommand, RejectApplicationResult>
    {
        private readonly IEventStoreRepository<ASDomainAggregate.Application> _repository;

        public RejectApplicationCommandHandler(IEventStoreRepository<ASDomainAggregate.Application> repository)
        {
            _repository = repository;
        }

        public async Task<RejectApplicationResult> Handle(
            RejectApplicationCommand request,
            CancellationToken cancellationToken)
        {
            var application = await _repository.LoadAsync(request.ApplicationId, cancellationToken);

            application.Reject(request.RejectedBy, request.Reason);

            await _repository.SaveAsync(application, cancellationToken);

            return new RejectApplicationResult
            {
                Id = application.Id,
                Status = application.Status.ToString(),
                Reason = request.Reason
            };
        }
    }
}
