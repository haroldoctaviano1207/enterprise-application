using EP.ApplicationService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace EP.ApplicationService.Domain.Workflow
{
    public sealed class WorkflowDefinition
    {
        public string WorkflowName { get; }
        private readonly Dictionary<ApplicationStatus, List<Transition>> _transitions = new();

        public WorkflowDefinition(string workflowName)
        {
            WorkflowName = workflowName;
        }

        public WorkflowDefinition AddTransition(
            ApplicationStatus from,
            ApplicationStatus to,
            string action,
            string? requiredRole = null)
        {
            if (!_transitions.ContainsKey(from))
                _transitions[from] = [];

            _transitions[from].Add(new Transition(from, to, action, requiredRole));
            return this;
        }

        public IReadOnlyList<Transition> GetAvailableTransitions(ApplicationStatus currentStatus)
        {
            return _transitions.TryGetValue(currentStatus, out var transitions)
                ? transitions.AsReadOnly()
                : [];
        }

        public bool CanTransition(ApplicationStatus from, ApplicationStatus to)
        {
            return _transitions.TryGetValue(from, out var transitions)
                && transitions.Any(t => t.To == to);
        }

        public bool IsTerminal(ApplicationStatus status)
        {
            return !_transitions.ContainsKey(status);
        }
    }
}
