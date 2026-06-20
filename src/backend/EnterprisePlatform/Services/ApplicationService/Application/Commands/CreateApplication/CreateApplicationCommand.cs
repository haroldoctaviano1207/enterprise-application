using MediatR;

namespace EP.ApplicationService.Application.Commands.CreateApplication
{
    public sealed record CreateApplicationCommand : IRequest<CreateApplicationResult>
    {
        public required string ApplicantName { get; init; }
        public required string ApplicationType { get; init; }
    }

    public sealed record CreateApplicationResult
    {
        public required Guid Id { get; init; }
        public required string Status { get; init; }
    }
}
