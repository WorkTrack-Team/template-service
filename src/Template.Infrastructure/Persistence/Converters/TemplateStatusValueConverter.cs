using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Template.Domain.Enums;

namespace Template.Infrastructure.Persistence.Converters;

/// <summary>
/// Value Converter для TemplateStatus (SmartEnum).
/// </summary>
public sealed class TemplateStatusValueConverter : ValueConverter<TemplateStatus, string>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="TemplateStatusValueConverter"/>.
    /// </summary>
    public TemplateStatusValueConverter()
        : base(
            v => v.Name,
            v => TemplateStatus.FromName(v, false))
    {
    }
}
