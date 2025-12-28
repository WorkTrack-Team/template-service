using Ardalis.GuardClauses;
using Template.Domain.Entities;
using Template.Domain.Enums;

namespace Template.Domain.Specifications;

/// <summary>
/// Интерфейс для спецификаций бизнес-правил.
/// </summary>
/// <typeparam name="T">Тип сущности для проверки.</typeparam>
public interface ISpecification<in T>
{
    /// <summary>
    /// Проверяет, удовлетворяет ли объект спецификации.
    /// </summary>
    /// <param name="entity">Сущность для проверки.</param>
    /// <returns>True, если сущность удовлетворяет спецификации.</returns>
    bool IsSatisfiedBy(T entity);
}

/// <summary>
/// Спецификация для проверки возможности отправки версии на ревью.
/// </summary>
public sealed class CanSubmitForReviewSpecification : ISpecification<TemplateVersion>
{
    /// <inheritdoc />
    public bool IsSatisfiedBy(TemplateVersion version)
    {
        Guard.Against.Null(version);
        return version.Status == TemplateStatus.Draft;
    }
}
