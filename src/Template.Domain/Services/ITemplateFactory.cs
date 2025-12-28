using System.Text.Json;
using Template.Domain.Entities;
using Template.Domain.Enums;
using Template.Domain.ValueObjects;
using WorkTrack.ServiceFoundation.Time;

namespace Template.Domain.Services;

/// <summary>
/// Фабрика для создания TemplateBundle.
/// </summary>
public interface ITemplateFactory
{
    /// <summary>
    /// Создает новый TemplateBundle.
    /// </summary>
    /// <param name="id">Уникальный идентификатор шаблона.</param>
    /// <param name="tenantId">ID арендатора.</param>
    /// <param name="type">Тип шаблона.</param>
    /// <param name="name">Название шаблона.</param>
    /// <param name="description">Описание шаблона.</param>
    /// <param name="metadata">Метаданные шаблона.</param>
    /// <param name="settings">Настройки шаблона.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    /// <returns>Созданный экземпляр TemplateBundle.</returns>
    TemplateBundle Create(
        Guid id,
        Guid tenantId,
        TemplateType type,
        TemplateName name,
        string? description = null,
        JsonDocument? metadata = null,
        JsonDocument? settings = null,
        IDateTimeProvider? dateTimeProvider = null);
}
