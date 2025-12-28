using Template.Domain.Entities;
using WorkTrack.ServiceFoundation.Time;

namespace Template.Domain.States;

/// <summary>
/// Состояние "Опубликовано" (State Pattern).
/// </summary>
public sealed class PublishedState : ITemplateVersionState
{
    /// <inheritdoc />
    public string Name => "Published";

    /// <inheritdoc />
    public void SubmitForReview(TemplateVersion version, Guid submittedBy, string? comment = null, IDateTimeProvider? dateTimeProvider = null)
    {
        throw new InvalidOperationException("Опубликованную версию нельзя отправить на ревью.");
    }

    /// <inheritdoc />
    public void Approve(TemplateVersion version, Guid reviewedBy, string? notes = null, int? rating = null, IDateTimeProvider? dateTimeProvider = null)
    {
        throw new InvalidOperationException("Опубликованную версию нельзя утвердить.");
    }

    /// <inheritdoc />
    public void Reject(TemplateVersion version, Guid reviewedBy, string reason, string? notes = null, IDateTimeProvider? dateTimeProvider = null)
    {
        throw new InvalidOperationException("Опубликованную версию нельзя отклонить.");
    }

    /// <inheritdoc />
    public void Publish(TemplateVersion version, Guid publishedBy, string? releaseNotes = null, IDateTimeProvider? dateTimeProvider = null)
    {
        throw new InvalidOperationException("Версия уже опубликована.");
    }
}
