using Ardalis.SharedKernel;

namespace Template.Domain.DomainEvents;

/// <summary>
/// Доменное событие отправки версии на ревью.
/// </summary>
public sealed class TemplateVersionSubmittedForReviewEvent : DomainEventBase
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="TemplateVersionSubmittedForReviewEvent"/>.
    /// </summary>
    /// <param name="versionId">ID версии.</param>
    /// <param name="templateBundleId">ID шаблона.</param>
    /// <param name="versionNumber">Номер версии.</param>
    /// <param name="submittedAt">Дата отправки на ревью.</param>
    public TemplateVersionSubmittedForReviewEvent(Guid versionId, Guid templateBundleId, int versionNumber, DateTime submittedAt)
    {
        VersionId = versionId;
        TemplateBundleId = templateBundleId;
        VersionNumber = versionNumber;
        SubmittedAt = submittedAt;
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
    /// Дата отправки на ревью.
    /// </summary>
    public DateTime SubmittedAt { get; }
}
