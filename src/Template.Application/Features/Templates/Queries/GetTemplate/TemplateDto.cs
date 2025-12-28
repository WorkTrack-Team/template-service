namespace Template.Application.Features.Templates.Queries.GetTemplate;

/// <summary>
/// DTO для шаблона.
/// </summary>
public sealed record TemplateDto(
    Guid Id,
    Guid TenantId,
    string Type,
    string Name,
    string? Description,
    int LatestVersion,
    int? PublishedVersion,
    int UsageCount,
    decimal? AverageRating,
    DateTime? LastUsedAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
