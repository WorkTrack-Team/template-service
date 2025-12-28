using Template.Domain.Entities;
using Template.Domain.Enums;
using Template.Domain.Specifications;
using Template.Domain.ValueObjects;
using WorkTrack.ServiceFoundation.Time;

namespace Template.UnitTests.Domain.Specifications;

/// <summary>
/// Unit тесты для CanModifyPublishedTemplateSpecification.
/// </summary>
public sealed class CanModifyPublishedTemplateSpecificationTests
{
    private readonly IDateTimeProvider _dateTimeProvider = new DateTimeProvider();

    [Fact]
    public void IsSatisfiedBy_WhenNoPublishedVersion_ShouldReturnTrue()
    {
        // Arrange
        TemplateBundle bundle = CreateTemplateBundle();
        var specification = new CanModifyPublishedTemplateSpecification();

        // Act
        bool result = specification.IsSatisfiedBy(bundle);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsSatisfiedBy_WhenHasPublishedVersion_ShouldReturnFalse()
    {
        // Arrange
        TemplateBundle bundle = CreateTemplateBundle();
        var versionId = Guid.NewGuid();
        var versionNumber = VersionNumber.First();
        var content = System.Text.Json.JsonDocument.Parse("""{"test": "value"}""");
        var contentHash = ContentHash.FromContent(content);
        bundle.CreateVersion(versionId, versionNumber, content, contentHash, _dateTimeProvider);
        bundle.PublishVersion(versionNumber, _dateTimeProvider);
        var specification = new CanModifyPublishedTemplateSpecification();

        // Act
        bool result = specification.IsSatisfiedBy(bundle);

        // Assert
        result.Should().BeFalse();
    }

    private TemplateBundle CreateTemplateBundle()
    {
        return new TemplateBundle(
            Guid.NewGuid(),
            Guid.NewGuid(),
            TemplateType.Workspace,
            TemplateName.FromString("Test Template"),
            null,
            null,
            null,
            _dateTimeProvider);
    }

    private sealed class DateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
        public DateTime Now => DateTime.Now;
        public DateOnly UtcToday => DateOnly.FromDateTime(DateTime.UtcNow);
    }
}
