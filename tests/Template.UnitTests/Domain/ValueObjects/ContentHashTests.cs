using System.Text.Json;
using Template.Domain.ValueObjects;

namespace Template.UnitTests.Domain.ValueObjects;

/// <summary>
/// Unit тесты для ContentHash value object.
/// </summary>
public sealed class ContentHashTests
{
    [Fact]
    public void FromString_ValidHash_ShouldCreateContentHash()
    {
        // Arrange
        string validHash = "0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF";

        // Act
        var result = ContentHash.FromString(validHash);

        // Assert
        result.Should().NotBeNull();
        result.Value.Should().Be(validHash);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void FromString_InvalidHash_ShouldThrowArgumentException(string? hash)
    {
        // Act & Assert
        Func<ContentHash> act = () => ContentHash.FromString(hash!);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void FromString_HashTooShort_ShouldThrowArgumentException()
    {
        // Arrange
        string shortHash = "A1B2C3"; // Too short (should be 64 chars)

        // Act & Assert
        Func<ContentHash> act = () => ContentHash.FromString(shortHash);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void FromString_HashWithInvalidCharacters_ShouldThrowArgumentException()
    {
        // Arrange
        string invalidHash = "G1H2I3J4K5L6M7N8O9P0Q1R2S3T4U5V6W7X8Y9Z0A1B2C3D4E5F6G7H8I9J0K1L2M3N4"; // Contains 'G' which is not hex

        // Act & Assert
        Func<ContentHash> act = () => ContentHash.FromString(invalidHash);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void FromContent_ShouldCalculateHash()
    {
        // Arrange
        var content = JsonDocument.Parse("""{"test": "value"}""");

        // Act
        var result = ContentHash.FromContent(content);

        // Assert
        result.Should().NotBeNull();
        result.Value.Should().HaveLength(64); // SHA256 produces 64 hex characters
        result.Value.Should().MatchRegex("^[0-9A-F]{64}$"); // Should be uppercase hex
    }

    [Fact]
    public void FromContent_SameContent_ShouldProduceSameHash()
    {
        // Arrange
        var content1 = JsonDocument.Parse("""{"test": "value"}""");
        var content2 = JsonDocument.Parse("""{"test": "value"}""");

        // Act
        var hash1 = ContentHash.FromContent(content1);
        var hash2 = ContentHash.FromContent(content2);

        // Assert
        hash1.Should().Be(hash2);
        hash1.Value.Should().Be(hash2.Value);
    }

    [Fact]
    public void FromContent_DifferentContent_ShouldProduceDifferentHash()
    {
        // Arrange
        var content1 = JsonDocument.Parse("""{"test": "value1"}""");
        var content2 = JsonDocument.Parse("""{"test": "value2"}""");

        // Act
        var hash1 = ContentHash.FromContent(content1);
        var hash2 = ContentHash.FromContent(content2);

        // Assert
        hash1.Should().NotBe(hash2);
        hash1.Value.Should().NotBe(hash2.Value);
    }

    [Fact]
    public void FromJsonString_ShouldCalculateHash()
    {
        // Arrange
        string jsonString = """{"test": "value"}""";

        // Act
        var result = ContentHash.FromJsonString(jsonString);

        // Assert
        result.Should().NotBeNull();
        result.Value.Should().HaveLength(64);
        result.Value.Should().MatchRegex("^[0-9A-F]{64}$");
    }

    [Fact]
    public void FromJsonString_SameString_ShouldProduceSameHash()
    {
        // Arrange
        string jsonString = """{"test": "value"}""";

        // Act
        var hash1 = ContentHash.FromJsonString(jsonString);
        var hash2 = ContentHash.FromJsonString(jsonString);

        // Assert
        hash1.Should().Be(hash2);
    }

    [Fact]
    public void ImplicitOperator_ContentHashToString_ShouldReturnValue()
    {
        // Arrange
        var content = JsonDocument.Parse("""{"test": "value"}""");
        var contentHash = ContentHash.FromContent(content);

        // Act
        string result = contentHash;

        // Assert
        result.Should().Be(contentHash.Value);
    }

    [Fact]
    public void Equals_SameHash_ShouldBeEqual()
    {
        // Arrange
        var content = JsonDocument.Parse("""{"test": "value"}""");
        var hash1 = ContentHash.FromContent(content);
        var hash2 = ContentHash.FromContent(content);

        // Act & Assert
        hash1.Should().Be(hash2);
        (hash1 == hash2).Should().BeTrue();
    }

    [Fact]
    public void Equals_DifferentHashes_ShouldNotBeEqual()
    {
        // Arrange
        var content1 = JsonDocument.Parse("""{"test": "value1"}""");
        var content2 = JsonDocument.Parse("""{"test": "value2"}""");
        var hash1 = ContentHash.FromContent(content1);
        var hash2 = ContentHash.FromContent(content2);

        // Act & Assert
        hash1.Should().NotBe(hash2);
        (hash1 != hash2).Should().BeTrue();
    }
}
