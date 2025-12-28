using Ardalis.GuardClauses;
using Template.Domain.Entities;
using Template.Domain.Enums;

namespace Template.Domain.Specifications;

/// <summary>
/// Спецификация для проверки возможности публикации версии.
/// </summary>
public sealed class CanPublishSpecification : ISpecification<TemplateVersion>
{
    /// <inheritdoc />
    public bool IsSatisfiedBy(TemplateVersion version)
    {
        Guard.Against.Null(version);
        return version.Status == TemplateStatus.Approved;
    }
}
