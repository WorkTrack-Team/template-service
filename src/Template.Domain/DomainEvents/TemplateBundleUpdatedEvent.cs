using Ardalis.SharedKernel;

namespace Template.Domain.DomainEvents;

/// <summary>
/// Доменное событие обновления шаблона.
/// </summary>
public sealed class TemplateBundleUpdatedEvent : DomainEventBase
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="TemplateBundleUpdatedEvent"/>.
    /// </summary>
    /// <param name="templateId">ID шаблона.</param>
    /// <param name="name">Название шаблона.</param>
    /// <param name="updatedAt">Дата обновления.</param>
    public TemplateBundleUpdatedEvent(Guid templateId, string name, DateTime updatedAt)
    {
        TemplateId = templateId;
        Name = name;
        UpdatedAt = updatedAt;
    }

    /// <summary>
    /// ID шаблона.
    /// </summary>
    public Guid TemplateId { get; }

    /// <summary>
    /// Название шаблона.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Дата обновления.
    /// </summary>
    public DateTime UpdatedAt { get; }
}
