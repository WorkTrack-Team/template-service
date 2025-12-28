using Template.Domain.Entities;
using Template.Domain.Enums;

namespace Template.Domain.States;

/// <summary>
/// Фабрика для создания состояний версии шаблона (State Pattern).
/// </summary>
public static class TemplateVersionStateFactory
{
    /// <summary>
    /// Создает состояние на основе статуса версии.
    /// </summary>
    /// <param name="status">Статус версии шаблона.</param>
    /// <returns>Состояние версии шаблона.</returns>
    /// <exception cref="ArgumentNullException">Если status равен null.</exception>
    /// <exception cref="ArgumentException">Если статус неизвестен.</exception>
    public static ITemplateVersionState CreateState(TemplateStatus status)
    {
        Guard.Against.Null(status);

        return status.Name switch
        {
            "Draft" => new DraftState(),
            "PendingReview" => new PendingReviewState(),
            "Approved" => new ApprovedState(),
            "Rejected" => new RejectedState(),
            "Published" => new PublishedState(),
            _ => throw new ArgumentException($"Неизвестный статус: {status.Name}", nameof(status))
        };
    }
}
