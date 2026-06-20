using EP.ApplicationService.Domain.Events;
using EP.BuildingBlocks.Domain;

namespace EP.ApplicationService.Infrastructure.Projections
{
    public sealed class ApplicationProjectionBuilder
    {
        private readonly ProjectionDbContext _context;

        public ApplicationProjectionBuilder(ProjectionDbContext context)
        {
            _context = context;
        }

        public async Task ProjectAsync(IDomainEvent @event, CancellationToken ct = default)
        {
            switch (@event)
            {
                case ApplicationCreatedEvent e:
                    _context.ApplicationSummaries.Add(new ApplicationSummary
                    {
                        Id = e.ApplicationId,
                        ApplicantName = e.ApplicantName,
                        ApplicationType = e.ApplicationType,
                        Status = "Draft",
                        CreatedAt = e.CreatedAt,
                        LastModifiedAt = e.CreatedAt
                    });
                    break;

                case ApplicationSubmittedEvent e:
                    var submitted = await _context.ApplicationSummaries.FindAsync([e.ApplicationId], ct);
                    if (submitted is not null)
                    {
                        submitted.Status = "Submitted";
                        submitted.SubmittedAt = e.SubmittedAt;
                        submitted.LastModifiedAt = e.SubmittedAt;
                    }
                    break;

                case ApplicationUnderReviewEvent e:
                    var reviewing = await _context.ApplicationSummaries.FindAsync([e.ApplicationId], ct);
                    if (reviewing is not null)
                    {
                        reviewing.Status = "UnderReview";
                        reviewing.LastModifiedAt = e.StartedAt;
                    }
                    break;

                case ApplicationApprovedEvent e:
                    var approved = await _context.ApplicationSummaries.FindAsync([e.ApplicationId], ct);
                    if (approved is not null)
                    {
                        approved.Status = "Approved";
                        approved.LastModifiedAt = e.ApprovedAt;
                    }
                    break;

                case ApplicationRejectedEvent e:
                    var rejected = await _context.ApplicationSummaries.FindAsync([e.ApplicationId], ct);
                    if (rejected is not null)
                    {
                        rejected.Status = "Rejected";
                        rejected.LastModifiedAt = e.RejectedAt;
                    }
                    break;
            }

            await _context.SaveChangesAsync(ct);
        }
    }
}
