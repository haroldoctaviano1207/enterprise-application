using MediatR;

namespace EP.ApplicationService.Application.Commands.StartReviewApplication
{
    public sealed record StartReviewApplicationCommand : IRequest<StartReviewApplicationResult>
    {
        public required Guid ApplicationId { get; init; }
        public required string ReviewerId { get; init; }
    }

    public sealed record StartReviewApplicationResult
    {
        public required Guid Id { get; init; }
        public required string Status { get; init; }
    }
}
