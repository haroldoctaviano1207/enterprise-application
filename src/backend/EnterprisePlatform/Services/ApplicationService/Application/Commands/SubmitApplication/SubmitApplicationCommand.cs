using MediatR;

namespace EP.ApplicationService.Application.Commands.SubmitApplication
{
    public sealed record SubmitApplicationCommand : IRequest<SubmitApplicationResult>
    {
        public required Guid ApplicationId { get; init; }
        public required string SubmittedBy { get; init; }
    }

    public sealed record SubmitApplicationResult
    {
        public required Guid Id { get; init; }
        public required string Status { get; init; }
    }
}
