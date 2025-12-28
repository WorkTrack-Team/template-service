using System.Text.Json;
using Template.Domain.Builders;
using Template.Domain.Entities;
using Template.Domain.ValueObjects;
using WorkTrack.ServiceFoundation.Time;

namespace Template.UnitTests.Domain.Builders;

/// <summary>
/// Unit тесты для TemplateVersionBuilder.
/// </summary>
public sealed class TemplateVersionBuilderTests
{
    private readonly IDateTimeProvider _dateTimeProvider = new DateTimeProvider();

    [Fact]
    public void Build_WithRequiredFields_CreatesTemplateVersion()
    {
        // Arrange
        var templateBundleId = Guid.NewGuid();
        var content = JsonDocument.Parse("""{"workspace": {"name": "Test"}}""");

        // Act
        TemplateVersion version = new TemplateVersionBuilder()
            .WithTemplateBundleId(templateBundleId)
            .WithFirstVersion()
            .WithContent(content)
            .Build();

        // Assert
        version.Should().NotBeNull();
        version.TemplateBundleId.Should().Be(templateBundleId);
        version.VersionNumber.Value.Should().Be(1);
        version.Content.Should().Be(content);
    }

    [Fact]
    public void Build_WithAllFields_CreatesCompleteTemplateVersion()
    {
        // Arrange
        var id = Guid.NewGuid();
        var templateBundleId = Guid.NewGuid();
        var versionNumber = VersionNumber.FromInt(2);
        var content = JsonDocument.Parse("""{"workspace": {"name": "Test"}}""");

        // Act
        TemplateVersion version = new TemplateVersionBuilder()
            .WithId(id)
            .WithTemplateBundleId(templateBundleId)
            .WithVersionNumber(versionNumber)
            .WithContent(content)
            .WithDateTimeProvider(_dateTimeProvider)
            .Build();

        // Assert
        version.Id.Should().Be(id);
        version.VersionNumber.Should().Be(versionNumber);
    }

    [Fact]
    public void Build_WithoutTemplateBundleId_ThrowsInvalidOperationException()
    {
        // Arrange & Act
        var content = JsonDocument.Parse("""{"workspace": {}}""");
        Func<TemplateVersion> act = () => new TemplateVersionBuilder()
            .WithFirstVersion()
            .WithContent(content)
            .Build();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*TemplateBundleId*");
    }

    [Fact]
    public void Build_WithoutVersionNumber_ThrowsInvalidOperationException()
    {
        // Arrange & Act
        var content = JsonDocument.Parse("""{"workspace": {}}""");
        Func<TemplateVersion> act = () => new TemplateVersionBuilder()
            .WithTemplateBundleId(Guid.NewGuid())
            .WithContent(content)
            .Build();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*VersionNumber*");
    }

    [Fact]
    public void Build_WithoutContent_ThrowsInvalidOperationException()
    {
        // Arrange & Act
        Func<TemplateVersion> act = () => new TemplateVersionBuilder()
            .WithTemplateBundleId(Guid.NewGuid())
            .WithFirstVersion()
            .Build();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Content*");
    }

    [Fact]
    public void WithVersionNumber_FromInt_CreatesVersionNumber()
    {
        // Arrange
        var content = JsonDocument.Parse("""{"workspace": {}}""");

        // Act
        TemplateVersion version = new TemplateVersionBuilder()
            .WithTemplateBundleId(Guid.NewGuid())
            .WithVersionNumber(5)
            .WithContent(content)
            .Build();

        // Assert
        version.VersionNumber.Value.Should().Be(5);
    }

    [Fact]
    public void WithContent_AutomaticallyCalculatesContentHash()
    {
        // Arrange
        var content = JsonDocument.Parse("""{"workspace": {"name": "Test"}}""");

        // Act
        TemplateVersion version = new TemplateVersionBuilder()
            .WithTemplateBundleId(Guid.NewGuid())
            .WithFirstVersion()
            .WithContent(content)
            .Build();

        // Assert
        version.ContentHash.Should().NotBeNull();
        version.ContentHash.Value.Should().HaveLength(64); // SHA256 hex string
    }

    private sealed class DateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
        public DateTime Now => DateTime.Now;
        public DateOnly UtcToday => DateOnly.FromDateTime(DateTime.UtcNow);
    }
}
