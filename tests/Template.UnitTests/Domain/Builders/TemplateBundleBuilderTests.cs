using Template.Domain.Builders;
using Template.Domain.Entities;
using Template.Domain.Enums;
using Template.Domain.ValueObjects;
using WorkTrack.ServiceFoundation.Time;

namespace Template.UnitTests.Domain.Builders;

/// <summary>
/// Unit тесты для TemplateBundleBuilder.
/// </summary>
public sealed class TemplateBundleBuilderTests
{
    private readonly IDateTimeProvider _dateTimeProvider = new DateTimeProvider();

    [Fact]
    public void Build_WithRequiredFields_CreatesTemplateBundle()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        TemplateType type = TemplateType.Workspace;
        var name = TemplateName.FromString("Test Template");

        // Act
        TemplateBundle template = new TemplateBundleBuilder()
            .WithTenantId(tenantId)
            .WithType(type)
            .WithName(name)
            .Build();

        // Assert
        template.Should().NotBeNull();
        template.TenantId.Should().Be(tenantId);
        template.Type.Should().Be(type);
        template.Name.Should().Be(name);
    }

    [Fact]
    public void Build_WithAllFields_CreatesCompleteTemplateBundle()
    {
        // Arrange
        var id = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        TemplateType type = TemplateType.Workspace;
        var name = TemplateName.FromString("Complete Template");

        // Act
        TemplateBundle template = new TemplateBundleBuilder()
            .WithId(id)
            .WithTenantId(tenantId)
            .WithType(type)
            .WithName(name)
            .WithDescription("Test Description")
            .WithDateTimeProvider(_dateTimeProvider)
            .Build();

        // Assert
        template.Id.Should().Be(id);
        template.Description.Should().Be("Test Description");
    }

    [Fact]
    public void Build_WithoutTenantId_ThrowsInvalidOperationException()
    {
        // Arrange & Act
        Func<TemplateBundle> act = () => new TemplateBundleBuilder()
            .WithType(TemplateType.Workspace)
            .WithName("Test")
            .Build();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*TenantId*");
    }

    [Fact]
    public void Build_WithoutType_ThrowsInvalidOperationException()
    {
        // Arrange & Act
        Func<TemplateBundle> act = () => new TemplateBundleBuilder()
            .WithTenantId(Guid.NewGuid())
            .WithName("Test")
            .Build();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Type*");
    }

    [Fact]
    public void Build_WithoutName_ThrowsInvalidOperationException()
    {
        // Arrange & Act
        Func<TemplateBundle> act = () => new TemplateBundleBuilder()
            .WithTenantId(Guid.NewGuid())
            .WithType(TemplateType.Workspace)
            .Build();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Name*");
    }

    [Fact]
    public void WithName_FromString_CreatesTemplateName()
    {
        // Arrange & Act
        TemplateBundle template = new TemplateBundleBuilder()
            .WithTenantId(Guid.NewGuid())
            .WithType(TemplateType.Workspace)
            .WithName("String Name")
            .Build();

        // Assert
        template.Name.Value.Should().Be("String Name");
    }

    private sealed class DateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
        public DateTime Now => DateTime.Now;
        public DateOnly UtcToday => DateOnly.FromDateTime(DateTime.UtcNow);
    }
}
