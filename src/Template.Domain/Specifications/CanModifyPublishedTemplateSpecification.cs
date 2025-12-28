using Ardalis.GuardClauses;
using Template.Domain.Entities;

namespace Template.Domain.Specifications;

/// <summary>
/// Спецификация для проверки возможности модификации опубликованного шаблона.
/// </summary>
public sealed class CanModifyPublishedTemplateSpecification : ISpecification<TemplateBundle>
{
    /// <inheritdoc />
    public bool IsSatisfiedBy(TemplateBundle bundle)
    {
        Guard.Against.Null(bundle);
        // Можно модифицировать, если нет опубликованной версии
        // или если есть специальные права
        return bundle.PublishedVersion == null;
    }
}
