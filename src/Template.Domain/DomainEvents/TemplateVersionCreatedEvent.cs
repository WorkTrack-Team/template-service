using Ardalis.SharedKernel;

namespace Template.Domain.DomainEvents;

/// <summary>
/// Доменное событие создания версии шаблона.
/// </summary>
public sealed class TemplateVersionCreatedEvent : DomainEventBase
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="TemplateVersionCreatedEvent"/>.
    /// </summary>
    /// <param name="versionId">ID версии.</param>
    /// <param name="templateBundleId">ID шаблона.</param>
    /// <param name="versionNumber">Номер версии.</param>
    /// <param name="createdAt">Дата создания.</param>
    public TemplateVersionCreatedEvent(Guid versionId, Guid templateBundleId, int versionNumber, DateTime createdAt)
    {
        VersionId = versionId;
        TemplateBundleId = templateBundleId;
        VersionNumber = versionNumber;
        CreatedAt = createdAt;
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
    /// Дата создания.
    /// </summary>
    public DateTime CreatedAt { get; }
}
