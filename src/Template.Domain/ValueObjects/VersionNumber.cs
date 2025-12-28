namespace Template.Domain.ValueObjects;

/// <summary>
/// Value Object для номера версии шаблона.
/// </summary>
public sealed record VersionNumber
{
    /// <summary>
    /// Номер версии (начинается с 1).
    /// </summary>
    public int Value { get; }

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="VersionNumber"/>.
    /// </summary>
    /// <param name="value">Номер версии.</param>
    /// <exception cref="ArgumentException">Если значение меньше 1.</exception>
    private VersionNumber(int value)
    {
        if (value < 1)
        {
            throw new ArgumentException("Номер версии должен быть больше 0.", nameof(value));
        }

        Value = value;
    }

    /// <summary>
    /// Создает VersionNumber из числа.
    /// </summary>
    /// <param name="value">Номер версии.</param>
    /// <returns>Экземпляр VersionNumber.</returns>
    /// <exception cref="ArgumentException">Если значение меньше 1.</exception>
    public static VersionNumber FromInt(int value)
    {
        return new VersionNumber(value);
    }

    /// <summary>
    /// Создает первую версию (1).
    /// </summary>
    /// <returns>VersionNumber со значением 1.</returns>
    public static VersionNumber First() => new VersionNumber(1);

    /// <summary>
    /// Создает следующую версию.
    /// </summary>
    /// <returns>VersionNumber со значением Value + 1.</returns>
    public VersionNumber Next() => new VersionNumber(Value + 1);

    /// <summary>
    /// Неявное преобразование в int.
    /// </summary>
    /// <param name="versionNumber">Номер версии.</param>
    /// <returns>Значение номера версии.</returns>
    public static implicit operator int(VersionNumber versionNumber) => versionNumber?.Value ?? 0;

    /// <summary>
    /// Неявное преобразование из int.
    /// </summary>
    /// <param name="value">Номер версии в виде числа.</param>
    /// <returns>Экземпляр VersionNumber.</returns>
    public static implicit operator VersionNumber(int value) => FromInt(value);

    /// <summary>
    /// Преобразует VersionNumber в int (альтернатива для implicit operator).
    /// </summary>
    /// <param name="versionNumber">Номер версии.</param>
    /// <returns>Значение номера версии.</returns>
    public static int ToInt32(VersionNumber versionNumber) => versionNumber?.Value ?? 0;

    /// <summary>
    /// Создает VersionNumber из int (альтернатива для implicit operator).
    /// </summary>
    /// <param name="value">Номер версии.</param>
    /// <returns>Экземпляр VersionNumber.</returns>
    /// <exception cref="ArgumentException">Если значение меньше 1.</exception>
    public static VersionNumber FromInt32(int value) => FromInt(value);
}