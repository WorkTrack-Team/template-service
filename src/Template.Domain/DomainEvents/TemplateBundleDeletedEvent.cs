using Ardalis.SharedKernel;

namespace Template.Domain.DomainEvents;

/// <summary>
/// Доменное событие удаления шаблона.
/// </summary>
public sealed class TemplateBundleDeletedEvent : DomainEventBase
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="TemplateBundleDeletedEvent"/>.
    /// </summary>
    /// <param name="templateId">ID шаблона.</param>
    /// <param name="deletedAt">Дата удаления.</param>
    public TemplateBundleDeletedEvent(Guid templateId, DateTime deletedAt)
    {
        TemplateId = templateId;
        DeletedAt = deletedAt;
    }

    /// <summary>
    /// ID шаблона.
    /// </summary>
    public Guid TemplateId { get; }

    /// <summary>
    /// Дата удаления.
    /// </summary>
    public DateTime DeletedAt { get; }
}
