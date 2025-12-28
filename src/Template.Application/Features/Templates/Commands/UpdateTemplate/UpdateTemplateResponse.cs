namespace Template.Application.Features.Templates.Commands.UpdateTemplate;

/// <summary>
/// Ответ на команду обновления шаблона.
/// </summary>
public sealed record UpdateTemplateResponse(
    Guid TemplateId,
    string Name,
    string? Description,
    DateTime UpdatedAt);
