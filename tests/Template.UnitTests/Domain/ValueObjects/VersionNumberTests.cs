using Template.Domain.ValueObjects;

namespace Template.UnitTests.Domain.ValueObjects;

/// <summary>
/// Unit тесты для VersionNumber value object.
/// </summary>
public sealed class VersionNumberTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(100)]
    [InlineData(int.MaxValue)]
    public void FromInt_ValidVersion_ShouldCreateVersionNumber(int version)
    {
        // Act
        var result = VersionNumber.FromInt(version);

        // Assert
        result.Should().NotBeNull();
        result.Value.Should().Be(version);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void FromInt_InvalidVersion_ShouldThrowArgumentException(int version)
    {
        // Act & Assert
        Func<VersionNumber> act = () => VersionNumber.FromInt(version);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void First_ShouldReturnVersionOne()
    {
        // Act
        var result = VersionNumber.First();

        // Assert
        result.Value.Should().Be(1);
    }

    [Fact]
    public void Next_ShouldIncrementVersion()
    {
        // Arrange
        var version = VersionNumber.FromInt(5);

        // Act
        VersionNumber nextVersion = version.Next();

        // Assert
        nextVersion.Value.Should().Be(6);
    }

    [Fact]
    public void ImplicitOperator_IntToVersionNumber_ShouldCreateVersionNumber()
    {
        // Act
        VersionNumber result = 5;

        // Assert
        result.Value.Should().Be(5);
    }

    [Fact]
    public void ImplicitOperator_VersionNumberToInt_ShouldReturnValue()
    {
        // Arrange
        var versionNumber = VersionNumber.FromInt(10);

        // Act
        int result = versionNumber;

        // Assert
        result.Should().Be(10);
    }

    [Fact]
    public void ToInt32_ShouldReturnValue()
    {
        // Arrange
        var versionNumber = VersionNumber.FromInt(15);

        // Act
        int result = VersionNumber.ToInt32(versionNumber);

        // Assert
        result.Should().Be(15);
    }

    [Fact]
    public void FromInt32_ShouldCreateVersionNumber()
    {
        // Act
        var result = VersionNumber.FromInt32(20);

        // Assert
        result.Value.Should().Be(20);
    }

    [Fact]
    public void Equals_SameVersion_ShouldBeEqual()
    {
        // Arrange
        var version1 = VersionNumber.FromInt(5);
        var version2 = VersionNumber.FromInt(5);

        // Act & Assert
        version1.Should().Be(version2);
        (version1 == version2).Should().BeTrue();
    }

    [Fact]
    public void Equals_DifferentVersions_ShouldNotBeEqual()
    {
        // Arrange
        var version1 = VersionNumber.FromInt(5);
        var version2 = VersionNumber.FromInt(6);

        // Act & Assert
        version1.Should().NotBe(version2);
        (version1 != version2).Should().BeTrue();
    }
}
