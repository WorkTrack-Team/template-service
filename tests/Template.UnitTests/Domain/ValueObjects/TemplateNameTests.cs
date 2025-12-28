using Ardalis.GuardClauses;
using Template.Domain.ValueObjects;

namespace Template.UnitTests.Domain.ValueObjects;

/// <summary>
/// Unit тесты для TemplateName value object.
/// </summary>
public sealed class TemplateNameTests
{
    [Theory]
    [InlineData("Valid Template Name")]
    [InlineData("Test Template")]
    [InlineData("A")]
    [InlineData("Template with 123 numbers")]
    public void FromString_ValidName_ShouldCreateTemplateName(string name)
    {
        Guard.Against.Null(name);

        // Act
        var result = TemplateName.FromString(name);

        // Assert
        result.Should().NotBeNull();
        result.Value.Should().Be(name.Trim());
    }

    [Theory]
    [InlineData("  Valid Template  ", "Valid Template")]
    [InlineData("  Test  ", "Test")]
    public void FromString_NameWithWhitespace_ShouldTrim(string input, string expected)
    {
        // Act
        var result = TemplateName.FromString(input);

        // Assert
        result.Value.Should().Be(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void FromString_InvalidName_ShouldThrowArgumentException(string? name)
    {
        // Act & Assert
        Func<TemplateName> act = () => TemplateName.FromString(name!);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void FromString_NameTooLong_ShouldThrowArgumentException()
    {
        // Arrange
        string longName = new ('a', 256); // Too long (max is 255)

        // Act & Assert
        Func<TemplateName> act = () => TemplateName.FromString(longName);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void ImplicitOperator_StringToTemplateName_ShouldCreateTemplateName()
    {
        // Act
        TemplateName result = "Test Template";

        // Assert
        result.Value.Should().Be("Test Template");
    }

    [Fact]
    public void ImplicitOperator_TemplateNameToString_ShouldReturnValue()
    {
        // Arrange
        var templateName = TemplateName.FromString("Test Template");

        // Act
        string result = templateName;

        // Assert
        result.Should().Be("Test Template");
    }

    [Fact]
    public void Equals_SameName_ShouldBeEqual()
    {
        // Arrange
        var name1 = TemplateName.FromString("Test Template");
        var name2 = TemplateName.FromString("Test Template");

        // Act & Assert
        name1.Should().Be(name2);
        (name1 == name2).Should().BeTrue();
    }

    [Fact]
    public void Equals_DifferentNames_ShouldNotBeEqual()
    {
        // Arrange
        var name1 = TemplateName.FromString("Template 1");
        var name2 = TemplateName.FromString("Template 2");

        // Act & Assert
        name1.Should().NotBe(name2);
        (name1 != name2).Should().BeTrue();
    }
}
