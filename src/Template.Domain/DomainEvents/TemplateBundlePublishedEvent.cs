using Ardalis.SharedKernel;

namespace Template.Domain.DomainEvents;

/// <summary>
/// Доменное событие публикации версии шаблона.
/// </summary>
public sealed class TemplateBundlePublishedEvent : DomainEventBase
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="TemplateBundlePublishedEvent"/>.
    /// </summary>
    /// <param name="templateId">ID шаблона.</param>
    /// <param name="version">Номер опубликованной версии.</param>
    /// <param name="publishedAt">Дата публикации.</param>
    public TemplateBundlePublishedEvent(Guid templateId, int version, DateTime publishedAt)
    {
        TemplateId = templateId;
        Version = version;
        PublishedAt = publishedAt;
    }

    /// <summary>
    /// ID шаблона.
    /// </summary>
    public Guid TemplateId { get; }

    /// <summary>
    /// Номер опубликованной версии.
    /// </summary>
    public int Version { get; }

    /// <summary>
    /// Дата публикации.
    /// </summary>
    public DateTime PublishedAt { get; }
}
