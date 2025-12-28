namespace Template.Application.Features.Templates.Commands.DeleteTemplate;

/// <summary>
/// Ответ на команду удаления шаблона.
/// </summary>
public sealed record DeleteTemplateResponse(
    Guid TemplateId,
    DateTime DeletedAt);
