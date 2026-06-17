using EP.ApplicationService.Domain.Enums;

namespace EP.ApplicationService.Domain.Workflow
{
    public static class WorkflowRegistry
    {
        private static readonly Dictionary<string, WorkflowDefinition> _workflows = new();

        static WorkflowRegistry()
        {
            Register(StandardApprovalWorkflow());
        }

        public static WorkflowDefinition GetWorkflow(string applicationType)
        {
            return _workflows.TryGetValue(applicationType, out var workflow)
                ? workflow
                : _workflows["Default"];
        }

        public static void Register(WorkflowDefinition workflow)
        {
            _workflows[workflow.WorkflowName] = workflow;
        }

        private static WorkflowDefinition StandardApprovalWorkflow()
        {
            return new WorkflowDefinition("Default")
                .AddTransition(ApplicationStatus.Draft, ApplicationStatus.Submitted, "Submit", requiredRole: "Applicant")
                .AddTransition(ApplicationStatus.Submitted, ApplicationStatus.UnderReview, "StartReview", requiredRole: "Reviewer")
                .AddTransition(ApplicationStatus.UnderReview, ApplicationStatus.Approved, "Approve", requiredRole: "Reviewer")
                .AddTransition(ApplicationStatus.UnderReview, ApplicationStatus.Rejected, "Reject", requiredRole: "Reviewer");
        }
    }
}
