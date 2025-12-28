using Ardalis.SharedKernel;

namespace Template.Domain.DomainEvents;

/// <summary>
/// Доменное событие утверждения версии шаблона.
/// </summary>
public sealed class TemplateVersionApprovedEvent : DomainEventBase
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="TemplateVersionApprovedEvent"/>.
    /// </summary>
    /// <param name="versionId">ID версии.</param>
    /// <param name="templateBundleId">ID шаблона.</param>
    /// <param name="versionNumber">Номер версии.</param>
    /// <param name="approvedAt">Дата утверждения.</param>
    public TemplateVersionApprovedEvent(Guid versionId, Guid templateBundleId, int versionNumber, DateTime approvedAt)
    {
        VersionId = versionId;
        TemplateBundleId = templateBundleId;
        VersionNumber = versionNumber;
        ApprovedAt = approvedAt;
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
    /// Дата утверждения.
    /// </summary>
    public DateTime ApprovedAt { get; }
}
