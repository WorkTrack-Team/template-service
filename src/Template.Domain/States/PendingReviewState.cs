using Template.Domain.Entities;
using Template.Domain.Enums;
using WorkTrack.ServiceFoundation.Time;

namespace Template.Domain.States;

/// <summary>
/// Состояние "На ревью" (State Pattern).
/// </summary>
public sealed class PendingReviewState : ITemplateVersionState
{
    /// <inheritdoc />
    public string Name => "PendingReview";

    /// <inheritdoc />
    public void SubmitForReview(TemplateVersion version, Guid submittedBy, string? comment = null, IDateTimeProvider? dateTimeProvider = null)
    {
        throw new InvalidOperationException("Версия уже отправлена на ревью.");
    }

    /// <inheritdoc />
    public void Approve(TemplateVersion version, Guid reviewedBy, string? notes = null, int? rating = null, IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.Null(version);
        // Бизнес-правило: валидация рейтинга
        if (rating.HasValue && (rating.Value < 1 || rating.Value > 5))
        {
            throw new ArgumentException("Рейтинг должен быть в диапазоне от 1 до 5", nameof(rating));
        }

        version.SetStatus(TemplateStatus.Approved, dateTimeProvider);
        version.SetReviewed(reviewedBy, notes, rating, dateTimeProvider);
    }

    /// <inheritdoc />
    public void Reject(TemplateVersion version, Guid reviewedBy, string reason, string? notes = null, IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.Null(version);
        version.SetStatus(TemplateStatus.Rejected, dateTimeProvider);
        version.SetRejected(reviewedBy, reason, notes, dateTimeProvider);
    }

    /// <inheritdoc />
    public void Publish(TemplateVersion version, Guid publishedBy, string? releaseNotes = null, IDateTimeProvider? dateTimeProvider = null)
    {
        throw new InvalidOperationException("Нельзя опубликовать версию из статуса PendingReview. Сначала утвердите версию.");
    }
}
