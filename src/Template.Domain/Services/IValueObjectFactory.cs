using System.Text.Json;
using Template.Domain.Enums;
using Template.Domain.ValueObjects;

namespace Template.Domain.Services;

/// <summary>
/// Фабрика для создания Value Objects.
/// </summary>
public interface IValueObjectFactory
{
    /// <summary>
    /// Создает TemplateType из строки.
    /// </summary>
    /// <param name="type">Тип шаблона в виде строки.</param>
    /// <returns>Экземпляр TemplateType.</returns>
    TemplateType CreateTemplateType(string type);

    /// <summary>
    /// Создает TemplateName из строки.
    /// </summary>
    /// <param name="name">Название шаблона в виде строки.</param>
    /// <returns>Экземпляр TemplateName.</returns>
    TemplateName CreateTemplateName(string name);

    /// <summary>
    /// Создает VersionNumber (первая версия).
    /// </summary>
    /// <returns>VersionNumber со значением 1.</returns>
    VersionNumber CreateFirstVersion();

    /// <summary>
    /// Создает ContentHash из контента.
    /// </summary>
    /// <param name="content">JSON контент шаблона.</param>
    /// <returns>Экземпляр ContentHash.</returns>
    ContentHash CreateContentHash(JsonDocument content);

    /// <summary>
    /// Создает JsonDocument из Dictionary.
    /// </summary>
    /// <param name="dictionary">Словарь для преобразования в JSON.</param>
    /// <returns>Экземпляр JsonDocument или null, если словарь пуст.</returns>
    JsonDocument? CreateJsonDocument(Dictionary<string, object>? dictionary);
}
