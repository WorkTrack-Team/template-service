using System.Text.Json;
using Template.Domain.Enums;
using Template.Domain.Services;
using Template.Domain.ValueObjects;

namespace Template.UnitTests.Domain.Services;

/// <summary>
/// Unit тесты для ValueObjectFactory.
/// </summary>
public sealed class ValueObjectFactoryTests
{
    private readonly ValueObjectFactory _factory;

    public ValueObjectFactoryTests()
    {
        _factory = new ValueObjectFactory();
    }

    [Theory]
    [InlineData("Workspace")]
    [InlineData("Project")]
    [InlineData("Workflow")]
    public void CreateTemplateType_ValidType_ShouldReturnTemplateType(string type)
    {
        // Act
        TemplateType result = _factory.CreateTemplateType(type);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(type);
    }

    [Fact]
    public void CreateTemplateType_InvalidType_ShouldThrowArgumentException()
    {
        // Act & Assert
        Func<TemplateType> act = () => _factory.CreateTemplateType("InvalidType");
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void CreateTemplateName_ValidName_ShouldReturnTemplateName()
    {
        // Arrange
        string name = "Test Template";

        // Act
        TemplateName result = _factory.CreateTemplateName(name);

        // Assert
        result.Should().NotBeNull();
        result.Value.Should().Be(name);
    }

    [Fact]
    public void CreateFirstVersion_ShouldReturnVersionOne()
    {
        // Act
        VersionNumber result = _factory.CreateFirstVersion();

        // Assert
        result.Should().NotBeNull();
        result.Value.Should().Be(1);
    }

    [Fact]
    public void CreateContentHash_WithContent_ShouldReturnContentHash()
    {
        // Arrange
        var content = JsonDocument.Parse("""{"test": "value"}""");

        // Act
        ContentHash result = _factory.CreateContentHash(content);

        // Assert
        result.Should().NotBeNull();
        result.Value.Should().HaveLength(64);
    }

    [Fact]
    public void CreateJsonDocument_WithDictionary_ShouldReturnJsonDocument()
    {
        // Arrange
        var dictionary = new Dictionary<string, object>
        {
            { "key1", "value1" },
            { "key2", 123 },
        };

        // Act
        JsonDocument? result = _factory.CreateJsonDocument(dictionary);

        // Assert
        result.Should().NotBeNull();
        result.RootElement.GetProperty("key1").GetString().Should().Be("value1");
        result.RootElement.GetProperty("key2").GetInt32().Should().Be(123);
    }

    [Fact]
    public void CreateJsonDocument_WithNull_ShouldReturnNull()
    {
        // Act
        JsonDocument? result = _factory.CreateJsonDocument(null);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void CreateJsonDocument_WithEmptyDictionary_ShouldReturnNull()
    {
        // Arrange
        var dictionary = new Dictionary<string, object>();

        // Act
        JsonDocument? result = _factory.CreateJsonDocument(dictionary);

        // Assert
        result.Should().BeNull();
    }
}
