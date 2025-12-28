using System.Text.Json;
using Template.Domain.Entities;
using Template.Domain.Enums;
using Template.Domain.Services;
using Template.Domain.ValueObjects;
using WorkTrack.ServiceFoundation.Time;

namespace Template.UnitTests.Domain.Services;

/// <summary>
/// Unit тесты для TemplateFactory.
/// </summary>
public sealed class TemplateFactoryTests
{
    private readonly TemplateFactory _factory;
    private readonly IDateTimeProvider _dateTimeProvider = new DateTimeProvider();

    public TemplateFactoryTests()
    {
        _factory = new TemplateFactory();
    }

    [Fact]
    public void Create_WithValidParameters_ShouldCreateTemplateBundle()
    {
        // Arrange
        var id = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        TemplateType type = TemplateType.Workspace;
        var name = TemplateName.FromString("Test Template");
        string description = "Test Description";
        var metadata = JsonDocument.Parse("""{"key": "value"}""");
        var settings = JsonDocument.Parse("""{"setting": "value"}""");

        // Act
        TemplateBundle result = _factory.Create(id, tenantId, type, name, description, metadata, settings, _dateTimeProvider);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(id);
        result.TenantId.Should().Be(tenantId);
        result.Type.Should().Be(type);
        result.Name.Should().Be(name);
        result.Description.Should().Be(description);
        result.Metadata.Should().Be(metadata);
        result.Settings.Should().Be(settings);
    }

    [Fact]
    public void Create_WithNullMetadata_ShouldCreateWithEmptyJson()
    {
        // Arrange
        var id = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        TemplateType type = TemplateType.Workspace;
        var name = TemplateName.FromString("Test Template");

        // Act
        TemplateBundle result = _factory.Create(id, tenantId, type, name, null, null, null, _dateTimeProvider);

        // Assert
        result.Should().NotBeNull();
        result.Metadata.Should().NotBeNull();
        result.Settings.Should().NotBeNull();
    }

    private sealed class DateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
        public DateTime Now => DateTime.Now;
        public DateOnly UtcToday => DateOnly.FromDateTime(DateTime.UtcNow);
    }
}
