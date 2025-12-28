using Template.Domain.Entities;
using Template.Domain.Enums;
using WorkTrack.ServiceFoundation.Time;

namespace Template.Domain.States;

/// <summary>
/// Состояние "Утверждено" (State Pattern).
/// </summary>
public sealed class ApprovedState : ITemplateVersionState
{
    /// <inheritdoc />
    public string Name => "Approved";

    /// <inheritdoc />
    public void SubmitForReview(TemplateVersion version, Guid submittedBy, string? comment = null, IDateTimeProvider? dateTimeProvider = null)
    {
        throw new InvalidOperationException("Версия уже утверждена. Можно только опубликовать.");
    }

    /// <inheritdoc />
    public void Approve(TemplateVersion version, Guid reviewedBy, string? notes = null, int? rating = null, IDateTimeProvider? dateTimeProvider = null)
    {
        throw new InvalidOperationException("Версия уже утверждена.");
    }

    /// <inheritdoc />
    public void Reject(TemplateVersion version, Guid reviewedBy, string reason, string? notes = null, IDateTimeProvider? dateTimeProvider = null)
    {
        throw new InvalidOperationException("Нельзя отклонить уже утвержденную версию.");
    }

    /// <inheritdoc />
    public void Publish(TemplateVersion version, Guid publishedBy, string? releaseNotes = null, IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.Null(version);
        version.SetStatus(TemplateStatus.Published, dateTimeProvider);
        version.SetPublished(publishedBy, releaseNotes, dateTimeProvider);
    }
}
