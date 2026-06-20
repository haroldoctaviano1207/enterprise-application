using EP.ApplicationService.Domain.Workflow;
using EP.BuildingBlocks.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EADomain = EP.ApplicationService.Domain.Agregates;

namespace EP.ApplicationService.Application.Queries.GetAvailableTransitions
{
    public sealed class GetAvailableTransitionsQueryHandler
        : IRequestHandler<GetAvailableTransitionsQuery, AvailableTransitionsDto>
    {
        private readonly IEventStoreRepository<EADomain.Application> _repository;

        public GetAvailableTransitionsQueryHandler(
            IEventStoreRepository<EADomain.Application> repository)
        {
            _repository = repository;
        }

        public async Task<AvailableTransitionsDto> Handle(
            GetAvailableTransitionsQuery request,
            CancellationToken cancellationToken)
        {
            var application = await _repository.LoadAsync(request.ApplicationId, cancellationToken);
            var workflow = WorkflowRegistry.GetWorkflow(application.ApplicationType);

            var transitions = workflow.GetAvailableTransitions(application.Status);

            return new AvailableTransitionsDto
            {
                ApplicationId = application.Id,
                CurrentStatus = application.Status.ToString(),
                IsTerminal = workflow.IsTerminal(application.Status),
                AvailableActions = transitions.Select(t => new TransitionDto
                {
                    Action = t.Action,
                    TargetStatus = t.To.ToString(),
                    RequiredRole = t.RequiredRole
                }).ToList()
            };
        }
    }
}
