using Ardalis.GuardClauses;
using Template.Domain.Entities;
using Template.Domain.Enums;

namespace Template.Domain.Specifications;

/// <summary>
/// Спецификация для проверки возможности утверждения версии.
/// </summary>
public sealed class CanApproveSpecification : ISpecification<TemplateVersion>
{
    /// <inheritdoc />
    public bool IsSatisfiedBy(TemplateVersion version)
    {
        Guard.Against.Null(version);
        return version.Status == TemplateStatus.PendingReview;
    }
}
