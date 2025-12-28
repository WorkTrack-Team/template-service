using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Template.Domain.ValueObjects;

/// <summary>
/// Value Object для хэша контента шаблона (SHA256).
/// </summary>
public sealed record ContentHash
{
    private const int HashLength = 64; // SHA256 produces 64 hex characters

    /// <summary>
    /// Хэш контента в формате hex string.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="ContentHash"/>.
    /// </summary>
    /// <param name="value">Хэш контента.</param>
    /// <exception cref="ArgumentException">Если значение не соответствует формату SHA256.</exception>
    private ContentHash(string value)
    {
        Guard.Against.NullOrWhiteSpace(value);

        value = value.Trim().ToUpperInvariant();

        if (value.Length != HashLength)
        {
            throw new ArgumentException($"Хэш контента должен быть длиной {HashLength} символов (SHA256).", nameof(value));
        }

        // Проверяем, что это hex string
        if (!value.All(c => (c >= '0' && c <= '9') || (c >= 'A' && c <= 'F')))
        {
            throw new ArgumentException("Хэш контента должен содержать только hex символы.", nameof(value));
        }

        Value = value;
    }

    /// <summary>
    /// Создает ContentHash из строки.
    /// </summary>
    /// <param name="value">Хэш контента.</param>
    /// <returns>Экземпляр ContentHash.</returns>
    public static ContentHash FromString(string value)
    {
        Guard.Against.NullOrWhiteSpace(value);
        return new ContentHash(value);
    }

    /// <summary>
    /// Вычисляет хэш из JSON контента.
    /// </summary>
    /// <param name="content">JSON контент.</param>
    /// <returns>ContentHash.</returns>
    public static ContentHash FromContent(JsonDocument content)
    {
        Guard.Against.Null(content);

        byte[] jsonBytes = Encoding.UTF8.GetBytes(content.RootElement.GetRawText());
        byte[] hashBytes = SHA256.HashData(jsonBytes);
        string hashString = Convert.ToHexString(hashBytes).ToUpperInvariant();

        return new ContentHash(hashString);
    }

    /// <summary>
    /// Вычисляет хэш из JSON строки.
    /// </summary>
    /// <param name="jsonString">JSON строка.</param>
    /// <returns>ContentHash.</returns>
    public static ContentHash FromJsonString(string jsonString)
    {
        Guard.Against.NullOrWhiteSpace(jsonString);

        byte[] jsonBytes = Encoding.UTF8.GetBytes(jsonString);
        byte[] hashBytes = SHA256.HashData(jsonBytes);
        string hashString = Convert.ToHexString(hashBytes).ToUpperInvariant();

        return new ContentHash(hashString);
    }

    /// <summary>
    /// Неявное преобразование в строку.
    /// </summary>
    /// <param name="contentHash">ContentHash для преобразования.</param>
    public static implicit operator string(ContentHash contentHash) => contentHash?.Value ?? string.Empty;
}