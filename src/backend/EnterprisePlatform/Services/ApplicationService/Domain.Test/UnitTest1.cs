using EP.ApplicationService.Domain.Enums;
using EP.ApplicationService.Domain.Events;
using EP.ApplicationService.Domain.Exceptions;
using EP.ApplicationService.Domain.Agregates;

namespace EP.ApplicationService.Domain.Tests;

public class UnitTest1
{
    [Fact]
    public void Create_WithValidData_ReturnsApplicationInDraftStatus()
    {
        var app = Application.Create("Yohan Pode", "LoanApplication");

        Assert.Equal(ApplicationStatus.Draft, app.Status);
        Assert.Equal("Yohan Pode", app.ApplicantName);
        Assert.Equal("LoanApplication", app.ApplicationType);
        Assert.NotEqual(Guid.Empty, app.Id);
    }

    [Fact]
    public void Create_RaisesApplicationCreatedEvent()
    {
        var app = Application.Create("Yohan Pode", "LoanApplication");

        var events = app.GetUncommittedEvents();
        Assert.Single(events);
        Assert.IsType<ApplicationCreatedEvent>(events[0]);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithInvalidName_ThrowsArgumentException(string? name)
    {
        Assert.Throws<ArgumentException>(() => Application.Create(name!, "LoanApplication"));
    }

    [Fact]
    public void Submit_FromDraft_TransitionsToSubmitted()
    {
        var app = Application.Create("Yohan Pode", "LoanApplication");

        app.Submit("user-123");

        Assert.Equal(ApplicationStatus.Submitted, app.Status);
        Assert.Equal("user-123", app.SubmittedBy);
    }

    [Fact]
    public void Submit_FromSubmitted_ThrowsInvalidStateException()
    {
        var app = Application.Create("Yohan Pode", "LoanApplication");
        app.Submit("user-123");

        Assert.Throws<InvalidApplicationStateException>(() => app.Submit("user-123"));
    }

    [Fact]
    public void Approve_FromUnderReview_TransitionsToApproved()
    {
        var app = Application.Create("Yohan Pode", "LoanApplication");
        app.Submit("user-123");
        app.StartReview("reviewer-456");

        app.Approve("reviewer-456");

        Assert.Equal(ApplicationStatus.Approved, app.Status);
        Assert.Equal("reviewer-456", app.ApprovedBy);
    }

    [Fact]
    public void Approve_FromDraft_ThrowsInvalidStateException()
    {
        var app = Application.Create("Yohan Pode", "LoanApplication");

        Assert.Throws<InvalidApplicationStateException>(() => app.Approve("reviewer-456"));
    }

    [Fact]
    public void Reject_WithoutReason_ThrowsArgumentException()
    {
        var app = Application.Create("Yohan Pode", "LoanApplication");
        app.Submit("user-123");
        app.StartReview("reviewer-456");

        Assert.Throws<ArgumentException>(() => app.Reject("reviewer-456", ""));
    }

    [Fact]
    public void Reject_FromUnderReview_TransitionsToRejected()
    {
        var app = Application.Create("Yohan Pode", "LoanApplication");
        app.Submit("user-123");
        app.StartReview("reviewer-456");

        app.Reject("reviewer-456", "Insufficient documentation");

        Assert.Equal(ApplicationStatus.Rejected, app.Status);
        Assert.Equal("Insufficient documentation", app.RejectionReason);
    }

    [Fact]
    public void ReplayEvents_RebuildsCorrectState()
    {
        // Simulate: create, submit, start review, approve
        var original = Application.Create("Yohan Pode", "LoanApplication");
        original.Submit("user-123");
        original.StartReview("reviewer-456");
        original.Approve("reviewer-456");

        // Grab all events
        var events = original.GetUncommittedEvents().ToList();

        // Rehydrate from events (simulates loading from event store)
        var rehydrated = (Application)Activator.CreateInstance(typeof(Application), nonPublic: true)!;
        rehydrated.ReplayEvents(events);

        Assert.Equal(original.Id, rehydrated.Id);
        Assert.Equal(original.Status, rehydrated.Status);
        Assert.Equal(original.ApplicantName, rehydrated.ApplicantName);
        Assert.Equal(original.ApprovedBy, rehydrated.ApprovedBy);
    }

    [Fact]
    public void FullLifecycle_ProducesCorrectEventStream()
    {
        var app = Application.Create("Yohan Pode", "LoanApplication");
        app.Submit("user-123");
        app.StartReview("reviewer-456");
        app.Reject("reviewer-456", "Missing income proof");

        var events = app.GetUncommittedEvents();

        Assert.Equal(4, events.Count);
        Assert.IsType<ApplicationCreatedEvent>(events[0]);
        Assert.IsType<ApplicationSubmittedEvent>(events[1]);
        Assert.IsType<ApplicationUnderReviewEvent>(events[2]);
        Assert.IsType<ApplicationRejectedEvent>(events[3]);
    }
}