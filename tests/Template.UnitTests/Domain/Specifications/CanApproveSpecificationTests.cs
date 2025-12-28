using Template.Domain.Entities;
using Template.Domain.Enums;
using Template.Domain.Specifications;
using Template.Domain.ValueObjects;
using WorkTrack.ServiceFoundation.Time;

namespace Template.UnitTests.Domain.Specifications;

/// <summary>
/// Unit тесты для CanApproveSpecification.
/// </summary>
public sealed class CanApproveSpecificationTests
{
    private readonly IDateTimeProvider _dateTimeProvider = new DateTimeProvider();

    [Fact]
    public void IsSatisfiedBy_WhenPendingReview_ShouldReturnTrue()
    {
        // Arrange
        TemplateVersion version = CreateDraftVersion();
        version.SubmitForReview(Guid.NewGuid(), null, _dateTimeProvider);
        var specification = new CanApproveSpecification();

        // Act
        bool result = specification.IsSatisfiedBy(version);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsSatisfiedBy_WhenDraft_ShouldReturnFalse()
    {
        // Arrange
        TemplateVersion version = CreateDraftVersion();
        var specification = new CanApproveSpecification();

        // Act
        bool result = specification.IsSatisfiedBy(version);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsSatisfiedBy_WhenApproved_ShouldReturnFalse()
    {
        // Arrange
        TemplateVersion version = CreateDraftVersion();
        version.SubmitForReview(Guid.NewGuid(), null, _dateTimeProvider);
        version.Approve(Guid.NewGuid(), null, null, _dateTimeProvider);
        var specification = new CanApproveSpecification();

        // Act
        bool result = specification.IsSatisfiedBy(version);

        // Assert
        result.Should().BeFalse();
    }

    private TemplateVersion CreateDraftVersion()
    {
        return new TemplateVersion(
            Guid.NewGuid(),
            Guid.NewGuid(),
            VersionNumber.First(),
            System.Text.Json.JsonDocument.Parse("""{"test": "value"}"""),
            ContentHash.FromJsonString("""{"test": "value"}"""),
            _dateTimeProvider);
    }

    private sealed class DateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
        public DateTime Now => DateTime.Now;
        public DateOnly UtcToday => DateOnly.FromDateTime(DateTime.UtcNow);
    }
}
