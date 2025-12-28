namespace Template.Application.Features.Templates.Commands.CreateTemplate;

/// <summary>
/// Ответ на команду создания шаблона.
/// </summary>
public sealed record CreateTemplateResponse(
    Guid TemplateId,
    Guid TenantId,
    string Type,
    string Name,
    int LatestVersion,
    DateTime CreatedAt);
