using EP.BuildingBlocks.Domain;
using MediatR;
using ASDomainAggregate = EP.ApplicationService.Domain.Agregates;

namespace EP.ApplicationService.Application.Commands.CreateApplication
{
    public sealed class CreateApplicationCommandHandler
        : IRequestHandler<CreateApplicationCommand, CreateApplicationResult>
    {
        private readonly IEventStoreRepository<ASDomainAggregate.Application> _repository;

        public CreateApplicationCommandHandler(IEventStoreRepository<ASDomainAggregate.Application> repository)
        {
            _repository = repository;
        }

        public async Task<CreateApplicationResult> Handle(
            CreateApplicationCommand request,
            CancellationToken cancellationToken)
        {
            var application = ASDomainAggregate.Application.Create(
                request.ApplicantName,
                request.ApplicationType);

            await _repository.SaveAsync(application, cancellationToken);

            return new CreateApplicationResult
            {
                Id = application.Id,
                Status = application.Status.ToString()
            };
        }
    }
}
