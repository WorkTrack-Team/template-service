using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Template.Domain.ValueObjects;

namespace Template.Infrastructure.Persistence.Converters;

/// <summary>
/// Value Converter для ContentHash.
/// </summary>
public sealed class ContentHashValueConverter : ValueConverter<ContentHash, string>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="ContentHashValueConverter"/>.
    /// </summary>
    public ContentHashValueConverter()
        : base(
            v => v.Value,
            v => ContentHash.FromString(v))
    {
    }
}
