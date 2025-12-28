using System.Text.Json;
using Template.Domain.Enums;
using Template.Domain.ValueObjects;

namespace Template.Domain.Services;

/// <summary>
/// Реализация фабрики для создания Value Objects.
/// </summary>
public sealed class ValueObjectFactory : IValueObjectFactory
{
    /// <inheritdoc />
    public TemplateType CreateTemplateType(string type)
    {
        if (!TemplateType.TryFromName(type, true, out TemplateType? templateType))
        {
            throw new ArgumentException($"Неизвестный тип шаблона: {type}", nameof(type));
        }

        return templateType;
    }

    /// <inheritdoc />
    public TemplateName CreateTemplateName(string name)
    {
        return TemplateName.FromString(name);
    }

    /// <inheritdoc />
    public VersionNumber CreateFirstVersion()
    {
        return VersionNumber.First();
    }

    /// <inheritdoc />
    public ContentHash CreateContentHash(JsonDocument content)
    {
        return ContentHash.FromContent(content);
    }

    /// <inheritdoc />
    public JsonDocument? CreateJsonDocument(Dictionary<string, object>? dictionary)
    {
        if (dictionary == null || dictionary.Count == 0)
        {
            return null;
        }

        string json = JsonSerializer.Serialize(dictionary);
        return JsonDocument.Parse(json);
    }
}
