namespace Template.Domain.ValueObjects;

/// <summary>
/// Value Object для названия шаблона.
/// </summary>
public sealed record TemplateName
{
    private const int MinLength = 1;
    private const int MaxLength = 255;

    /// <summary>
    /// Название шаблона.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="TemplateName"/>.
    /// </summary>
    /// <param name="value">Название шаблона.</param>
    /// <exception cref="ArgumentException">Если значение пустое, null, слишком короткое или длинное.</exception>
    private TemplateName(string value)
    {
        Guard.Against.NullOrWhiteSpace(value);

        value = value.Trim();

        if (value.Length < MinLength)
        {
            throw new ArgumentException($"Название шаблона не может быть короче {MinLength} символов.", nameof(value));
        }

        if (value.Length > MaxLength)
        {
            throw new ArgumentException($"Название шаблона не может быть длиннее {MaxLength} символов.", nameof(value));
        }

        Value = value;
    }

    /// <summary>
    /// Создает TemplateName из строки.
    /// </summary>
    /// <param name="value">Название шаблона.</param>
    /// <returns>Экземпляр TemplateName.</returns>
    /// <exception cref="ArgumentException">Если значение не соответствует требованиям.</exception>
    public static TemplateName FromString(string value)
    {
        Guard.Against.NullOrWhiteSpace(value);
        return new TemplateName(value);
    }

    /// <summary>
    /// Неявное преобразование в строку.
    /// </summary>
    /// <param name="templateName">Название шаблона для преобразования.</param>
    /// <returns>Значение названия шаблона или пустая строка, если templateName равен null.</returns>
    public static implicit operator string(TemplateName templateName) => templateName?.Value ?? string.Empty;

    /// <summary>
    /// Неявное преобразование из строки.
    /// </summary>
    /// <param name="value">Строка для преобразования в TemplateName.</param>
    public static implicit operator TemplateName(string value) => value == null ? null! : FromString(value);
}
