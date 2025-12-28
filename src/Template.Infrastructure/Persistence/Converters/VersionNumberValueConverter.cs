using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Template.Domain.ValueObjects;

namespace Template.Infrastructure.Persistence.Converters;

/// <summary>
/// Value Converter для VersionNumber.
/// </summary>
public sealed class VersionNumberValueConverter : ValueConverter<VersionNumber, int>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="VersionNumberValueConverter"/>.
    /// </summary>
    public VersionNumberValueConverter()
        : base(
            v => v.Value,
            v => VersionNumber.FromInt(v))
    {
    }
}
