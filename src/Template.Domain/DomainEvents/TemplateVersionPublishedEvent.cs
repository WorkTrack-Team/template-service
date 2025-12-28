using Ardalis.SharedKernel;

namespace Template.Domain.DomainEvents;

/// <summary>
/// Доменное событие публикации версии шаблона.
/// </summary>
public sealed class TemplateVersionPublishedEvent : DomainEventBase
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="TemplateVersionPublishedEvent"/>.
    /// </summary>
    /// <param name="versionId">ID версии.</param>
    /// <param name="templateBundleId">ID шаблона.</param>
    /// <param name="versionNumber">Номер версии.</param>
    /// <param name="publishedAt">Дата публикации.</param>
    public TemplateVersionPublishedEvent(Guid versionId, Guid templateBundleId, int versionNumber, DateTime publishedAt)
    {
        VersionId = versionId;
        TemplateBundleId = templateBundleId;
        VersionNumber = versionNumber;
        PublishedAt = publishedAt;
    }

    /// <summary>
    /// ID версии.
    /// </summary>
    public Guid VersionId { get; }

    /// <summary>
    /// ID шаблона.
    /// </summary>
    public Guid TemplateBundleId { get; }

    /// <summary>
    /// Номер версии.
    /// </summary>
    public int VersionNumber { get; }

    /// <summary>
    /// Дата публикации.
    /// </summary>
    public DateTime PublishedAt { get; }
}
