using Template.Domain.Entities;
using Template.Domain.ValueObjects;
using WorkTrack.ServiceFoundation.Time;

namespace Template.Domain.States;

/// <summary>
/// Интерфейс состояния версии шаблона (State Pattern).
/// </summary>
public interface ITemplateVersionState
{
    /// <summary>
    /// Название состояния.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Отправляет версию на ревью.
    /// </summary>
    /// <param name="version">Версия шаблона.</param>
    /// <param name="submittedBy">ID пользователя, отправившего на ревью.</param>
    /// <param name="comment">Комментарий при отправке на ревью.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    void SubmitForReview(TemplateVersion version, Guid submittedBy, string? comment = null, IDateTimeProvider? dateTimeProvider = null);

    /// <summary>
    /// Утверждает версию.
    /// </summary>
    /// <param name="version">Версия шаблона.</param>
    /// <param name="reviewedBy">ID пользователя, утвердившего версию.</param>
    /// <param name="notes">Заметки при утверждении.</param>
    /// <param name="rating">Рейтинг версии.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    void Approve(TemplateVersion version, Guid reviewedBy, string? notes = null, int? rating = null, IDateTimeProvider? dateTimeProvider = null);

    /// <summary>
    /// Отклоняет версию.
    /// </summary>
    /// <param name="version">Версия шаблона.</param>
    /// <param name="reviewedBy">ID пользователя, отклонившего версию.</param>
    /// <param name="reason">Причина отклонения.</param>
    /// <param name="notes">Заметки при отклонении.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    void Reject(TemplateVersion version, Guid reviewedBy, string reason, string? notes = null, IDateTimeProvider? dateTimeProvider = null);

    /// <summary>
    /// Публикует версию.
    /// </summary>
    /// <param name="version">Версия шаблона.</param>
    /// <param name="publishedBy">ID пользователя, опубликовавшего версию.</param>
    /// <param name="releaseNotes">Заметки о релизе.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    void Publish(TemplateVersion version, Guid publishedBy, string? releaseNotes = null, IDateTimeProvider? dateTimeProvider = null);
}
