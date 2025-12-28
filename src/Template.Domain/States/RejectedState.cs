using Template.Domain.Entities;
using WorkTrack.ServiceFoundation.Time;

namespace Template.Domain.States;

/// <summary>
/// Состояние "Отклонено" (State Pattern).
/// </summary>
public sealed class RejectedState : ITemplateVersionState
{
    /// <inheritdoc />
    public string Name => "Rejected";

    /// <inheritdoc />
    public void SubmitForReview(TemplateVersion version, Guid submittedBy, string? comment = null, IDateTimeProvider? dateTimeProvider = null)
    {
        throw new InvalidOperationException("Отклоненную версию нельзя отправить на ревью. Создайте новую версию.");
    }

    /// <inheritdoc />
    public void Approve(TemplateVersion version, Guid reviewedBy, string? notes = null, int? rating = null, IDateTimeProvider? dateTimeProvider = null)
    {
        throw new InvalidOperationException("Отклоненную версию нельзя утвердить. Создайте новую версию.");
    }

    /// <inheritdoc />
    public void Reject(TemplateVersion version, Guid reviewedBy, string reason, string? notes = null, IDateTimeProvider? dateTimeProvider = null)
    {
        throw new InvalidOperationException("Версия уже отклонена.");
    }

    /// <inheritdoc />
    public void Publish(TemplateVersion version, Guid publishedBy, string? releaseNotes = null, IDateTimeProvider? dateTimeProvider = null)
    {
        throw new InvalidOperationException("Отклоненную версию нельзя опубликовать. Создайте новую версию.");
    }
}
