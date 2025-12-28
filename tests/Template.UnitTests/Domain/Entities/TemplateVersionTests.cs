using Template.Domain.Entities;
using Template.Domain.Enums;
using Template.Domain.Specifications;
using Template.Domain.ValueObjects;
using WorkTrack.ServiceFoundation.Time;

namespace Template.UnitTests.Domain.Entities;

/// <summary>
/// Unit тесты для TemplateVersion.
/// </summary>
public sealed class TemplateVersionTests
{
    private readonly IDateTimeProvider _dateTimeProvider = new DateTimeProvider();

    [Fact]
    public void SubmitForReview_WhenDraft_ChangesStatusToPendingReview()
    {
        // Arrange
        TemplateVersion version = CreateDraftVersion();
        var userId = Guid.NewGuid();

        // Act
        version.SubmitForReview(userId, "Ready for review", _dateTimeProvider);

        // Assert
        version.Status.Should().Be(TemplateStatus.PendingReview);
        version.SubmittedAt.Should().NotBeNull();
        version.SubmittedBy.Should().Be(userId);
        version.SubmittedComment.Should().Be("Ready for review");
    }

    [Fact]
    public void SubmitForReview_WhenNotDraft_ThrowsInvalidOperationException()
    {
        // Arrange
        TemplateVersion version = CreateDraftVersion();
        var userId = Guid.NewGuid();
        version.SubmitForReview(userId, null, _dateTimeProvider); // Переводим в PendingReview

        // Act & Assert
        Action act = () => version.SubmitForReview(userId, null, _dateTimeProvider);
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*отправлена на ревью*");
    }

    [Fact]
    public void Approve_WhenPendingReview_ChangesStatusToApproved()
    {
        // Arrange
        TemplateVersion version = CreateDraftVersion();
        var reviewerId = Guid.NewGuid();
        version.SubmitForReview(reviewerId, null, _dateTimeProvider);

        // Act
        version.Approve(reviewerId, "Great template!", 5, _dateTimeProvider);

        // Assert
        version.Status.Should().Be(TemplateStatus.Approved);
        version.ReviewedAt.Should().NotBeNull();
        version.ReviewedBy.Should().Be(reviewerId);
        version.ReviewNotes.Should().Be("Great template!");
        version.Rating.Should().Be(5);
    }

    [Fact]
    public void Approve_WhenNotPendingReview_ThrowsInvalidOperationException()
    {
        // Arrange
        TemplateVersion version = CreateDraftVersion();
        var reviewerId = Guid.NewGuid();

        // Act & Assert
        Action act = () => version.Approve(reviewerId, null, null, _dateTimeProvider);
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*отправьте на ревью*");
    }

    [Fact]
    public void Approve_WithInvalidRating_ThrowsArgumentException()
    {
        // Arrange
        TemplateVersion version = CreateDraftVersion();
        var reviewerId = Guid.NewGuid();
        version.SubmitForReview(reviewerId, null, _dateTimeProvider);

        // Act & Assert
        Action act = () => version.Approve(reviewerId, null, 6, _dateTimeProvider);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*рейтинг*");
    }

    [Fact]
    public void Reject_WhenPendingReview_ChangesStatusToRejected()
    {
        // Arrange
        TemplateVersion version = CreateDraftVersion();
        var reviewerId = Guid.NewGuid();
        version.SubmitForReview(reviewerId, null, _dateTimeProvider);

        // Act
        version.Reject(reviewerId, "Incomplete workflow", "Need more automation rules", _dateTimeProvider);

        // Assert
        version.Status.Should().Be(TemplateStatus.Rejected);
        version.StatusReason.Should().Be("Incomplete workflow");
        version.ReviewNotes.Should().Be("Need more automation rules");
        version.ReviewedAt.Should().NotBeNull();
    }

    [Fact]
    public void Publish_WhenApproved_ChangesStatusToPublished()
    {
        // Arrange
        TemplateVersion version = CreateDraftVersion();
        var userId = Guid.NewGuid();
        version.SubmitForReview(userId, null, _dateTimeProvider);
        version.Approve(userId, null, null, _dateTimeProvider);

        // Act
        version.Publish(userId, "Initial release", _dateTimeProvider);

        // Assert
        version.Status.Should().Be(TemplateStatus.Published);
        version.PublishedAt.Should().NotBeNull();
        version.PublishedBy.Should().Be(userId);
        version.ReleaseNotes.Should().Be("Initial release");
    }

    [Fact]
    public void Publish_WhenNotApproved_ThrowsInvalidOperationException()
    {
        // Arrange
        TemplateVersion version = CreateDraftVersion();
        var userId = Guid.NewGuid();

        // Act & Assert
        Action act = () => version.Publish(userId, null, _dateTimeProvider);
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*утвердите*");
    }

    [Fact]
    public void CanSubmitForReviewSpecification_WhenDraft_ReturnsTrue()
    {
        // Arrange
        TemplateVersion version = CreateDraftVersion();
        var specification = new CanSubmitForReviewSpecification();

        // Act
        bool result = specification.IsSatisfiedBy(version);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void CanSubmitForReviewSpecification_WhenNotDraft_ReturnsFalse()
    {
        // Arrange
        TemplateVersion version = CreateDraftVersion();
        var userId = Guid.NewGuid();
        version.SubmitForReview(userId, null, _dateTimeProvider);
        var specification = new CanSubmitForReviewSpecification();

        // Act
        bool result = specification.IsSatisfiedBy(version);

        // Assert
        result.Should().BeFalse();
    }

    private TemplateVersion CreateDraftVersion()
    {
        var id = Guid.NewGuid();
        var templateBundleId = Guid.NewGuid();
        var versionNumber = VersionNumber.First();
        var content = System.Text.Json.JsonDocument.Parse("""{"workspace": {"name": "Test"}}""");
        var contentHash = ContentHash.FromContent(content);

        return new TemplateVersion(
            id,
            templateBundleId,
            versionNumber,
            content,
            contentHash,
            _dateTimeProvider);
    }

    private sealed class DateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
        public DateTime Now => DateTime.Now;
        public DateOnly UtcToday => DateOnly.FromDateTime(DateTime.UtcNow);
    }
}
