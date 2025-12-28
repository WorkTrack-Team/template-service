using Ardalis.SharedKernel;

namespace Template.Domain.DomainEvents;

/// <summary>
/// Доменное событие отклонения версии шаблона.
/// </summary>
public sealed class TemplateVersionRejectedEvent : DomainEventBase
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="TemplateVersionRejectedEvent"/>.
    /// </summary>
    /// <param name="versionId">ID версии.</param>
    /// <param name="templateBundleId">ID шаблона.</param>
    /// <param name="versionNumber">Номер версии.</param>
    /// <param name="reason">Причина отклонения.</param>
    /// <param name="rejectedAt">Дата отклонения.</param>
    public TemplateVersionRejectedEvent(Guid versionId, Guid templateBundleId, int versionNumber, string reason, DateTime rejectedAt)
    {
        VersionId = versionId;
        TemplateBundleId = templateBundleId;
        VersionNumber = versionNumber;
        Reason = reason;
        RejectedAt = rejectedAt;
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
    /// Причина отклонения.
    /// </summary>
    public string Reason { get; }

    /// <summary>
    /// Дата отклонения.
    /// </summary>
    public DateTime RejectedAt { get; }
}
