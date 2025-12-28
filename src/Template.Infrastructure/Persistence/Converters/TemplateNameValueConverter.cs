using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Template.Domain.ValueObjects;

namespace Template.Infrastructure.Persistence.Converters;

/// <summary>
/// Value Converter для TemplateName.
/// </summary>
public sealed class TemplateNameValueConverter : ValueConverter<TemplateName, string>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="TemplateNameValueConverter"/>.
    /// </summary>
    public TemplateNameValueConverter()
        : base(
            v => v.Value,
            v => TemplateName.FromString(v))
    {
    }
}
