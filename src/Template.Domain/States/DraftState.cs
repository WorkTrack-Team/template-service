using Template.Domain.Entities;
using Template.Domain.Enums;
using WorkTrack.ServiceFoundation.Time;

namespace Template.Domain.States;

/// <summary>
/// Состояние "Черновик" (State Pattern).
/// </summary>
public sealed class DraftState : ITemplateVersionState
{
    /// <inheritdoc />
    public string Name => "Draft";

    /// <inheritdoc />
    public void SubmitForReview(TemplateVersion version, Guid submittedBy, string? comment = null, IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.Null(version);
        version.SetStatus(TemplateStatus.PendingReview, dateTimeProvider);
        version.SetSubmitted(submittedBy, comment, dateTimeProvider);
    }

    /// <inheritdoc />
    public void Approve(TemplateVersion version, Guid reviewedBy, string? notes = null, int? rating = null, IDateTimeProvider? dateTimeProvider = null)
    {
        throw new InvalidOperationException("Нельзя утвердить версию из статуса Draft. Сначала отправьте на ревью.");
    }

    /// <inheritdoc />
    public void Reject(TemplateVersion version, Guid reviewedBy, string reason, string? notes = null, IDateTimeProvider? dateTimeProvider = null)
    {
        throw new InvalidOperationException("Нельзя отклонить версию из статуса Draft. Сначала отправьте на ревью.");
    }

    /// <inheritdoc />
    public void Publish(TemplateVersion version, Guid publishedBy, string? releaseNotes = null, IDateTimeProvider? dateTimeProvider = null)
    {
        throw new InvalidOperationException("Нельзя опубликовать версию из статуса Draft. Сначала отправьте на ревью и утвердите.");
    }
}
