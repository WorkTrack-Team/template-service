using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Template.Domain.Enums;

namespace Template.Infrastructure.Persistence.Converters;

/// <summary>
/// Value Converter для TemplateType (SmartEnum).
/// </summary>
public sealed class TemplateTypeValueConverter : ValueConverter<TemplateType, string>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="TemplateTypeValueConverter"/>.
    /// </summary>
    public TemplateTypeValueConverter()
        : base(
            v => v.Name,
            v => TemplateType.FromName(v, false))
    {
    }
}
