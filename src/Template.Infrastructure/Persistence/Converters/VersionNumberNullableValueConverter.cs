using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Template.Domain.ValueObjects;

namespace Template.Infrastructure.Persistence.Converters;

/// <summary>
/// Value Converter для nullable VersionNumber.
/// </summary>
public sealed class VersionNumberNullableValueConverter : ValueConverter<VersionNumber?, int?>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="VersionNumberNullableValueConverter"/>.
    /// </summary>
    public VersionNumberNullableValueConverter()
        : base(
            v => v != null ? v.Value : null,
            v => v.HasValue ? VersionNumber.FromInt(v.Value) : null)
    {
    }
}
