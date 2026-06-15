using EP.ApplicationService.Domain.Constants;
using EP.ApplicationService.Domain.Enums;
using EP.ApplicationService.Domain.Events;
using EP.ApplicationService.Domain.Exceptions;
using EP.BuildingBlocks.Domain;

namespace EP.ApplicationService.Domain.Agregates
{
    public sealed class Application : AggregateRoot
    {
        public string ApplicantName { get; private set; } = string.Empty;
        public string ApplicationType { get; private set; } = string.Empty;
        public ApplicationStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? SubmittedAt { get; private set; }
        public string? SubmittedBy { get; private set; }
        public string? ReviewerId { get; private set; }
        public string? ApprovedBy { get; private set; }
        public string? RejectedBy { get; private set; }
        public string? RejectionReason { get; private set; }

        private Application() { }

        public static Application Create(string applicantName, string applicationType)
        {
            if (string.IsNullOrWhiteSpace(applicantName))
                throw new ArgumentException("Applicant name is required.", nameof(applicantName));

            if (string.IsNullOrWhiteSpace(applicationType))
                throw new ArgumentException("Application type is required.", nameof(applicationType));

            var application = new Application();

            application.RaiseEvent(new ApplicationCreatedEvent
            {
                ApplicationId = Guid.NewGuid(),
                ApplicantName = applicantName.Trim(),
                ApplicationType = applicationType.Trim(),
                CreatedAt = DateTime.UtcNow
            });

            return application;
        }

        public void Submit(string submittedBy)
        {
            if (Status != ApplicationStatus.Draft)
                throw new InvalidApplicationStateException(Status.ToString(), ApplicationAction.Submit);

            if (string.IsNullOrWhiteSpace(submittedBy))
                throw new ArgumentException("Submitter identity is required.", nameof(submittedBy));

            RaiseEvent(new ApplicationSubmittedEvent
            {
                ApplicationId = Id,
                SubmittedAt = DateTime.UtcNow,
                SubmittedBy = submittedBy
            });
        }

        public void StartReview(string reviewerId)
        {
            if (Status != ApplicationStatus.Submitted)
                throw new InvalidApplicationStateException(Status.ToString(), ApplicationAction.StartReview);

            if (string.IsNullOrWhiteSpace(reviewerId))
                throw new ArgumentException("Reviewer identity is required.", nameof(reviewerId));

            RaiseEvent(new ApplicationUnderReviewEvent
            {
                ApplicationId = Id,
                ReviewerId = reviewerId,
                StartedAt = DateTime.UtcNow
            });
        }

        public void Approve(string approvedBy)
        {
            if (Status != ApplicationStatus.UnderReview)
                throw new InvalidApplicationStateException(Status.ToString(), ApplicationAction.Approve);

            if (string.IsNullOrWhiteSpace(approvedBy))
                throw new ArgumentException("Approver identity is required.", nameof(approvedBy));

            RaiseEvent(new ApplicationApprovedEvent
            {
                ApplicationId = Id,
                ApprovedBy = approvedBy,
                ApprovedAt = DateTime.UtcNow
            });
        }

        public void Reject(string rejectedBy, string reason)
        {
            if (Status != ApplicationStatus.UnderReview)
                throw new InvalidApplicationStateException(Status.ToString(), ApplicationAction.Reject);

            if (string.IsNullOrWhiteSpace(rejectedBy))
                throw new ArgumentException("Rejector identity is required.", nameof(rejectedBy));

            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("Rejection reason is required.", nameof(reason));

            RaiseEvent(new ApplicationRejectedEvent
            {
                ApplicationId = Id,
                RejectedBy = rejectedBy,
                Reason = reason.Trim(),
                RejectedAt = DateTime.UtcNow
            });
        }

        protected override void ApplyEvent(IDomainEvent @event)
        {
            switch (@event)
            {
                case ApplicationCreatedEvent e:
                    Id = e.ApplicationId;
                    ApplicantName = e.ApplicantName;
                    ApplicationType = e.ApplicationType;
                    Status = ApplicationStatus.Draft;
                    CreatedAt = e.CreatedAt;
                    break;

                case ApplicationSubmittedEvent e:
                    Status = ApplicationStatus.Submitted;
                    SubmittedAt = e.SubmittedAt;
                    SubmittedBy = e.SubmittedBy;
                    break;

                case ApplicationUnderReviewEvent e:
                    Status = ApplicationStatus.UnderReview;
                    ReviewerId = e.ReviewerId;
                    break;

                case ApplicationApprovedEvent e:
                    Status = ApplicationStatus.Approved;
                    ApprovedBy = e.ApprovedBy;
                    break;

                case ApplicationRejectedEvent e:
                    Status = ApplicationStatus.Rejected;
                    RejectedBy = e.RejectedBy;
                    RejectionReason = e.Reason;
                    break;

                default:
                    throw new InvalidOperationException($"Unknown event type: {@event.GetType().Name}");
            }
        }
    }
}
