namespace Template.Application.Features.Templates.Commands.ApproveTemplate;

/// <summary>
/// Ответ на команду утверждения версии шаблона.
/// </summary>
public sealed record ApproveTemplateResponse(
    Guid VersionId,
    Guid TemplateId,
    int VersionNumber,
    string Status,
    DateTime ReviewedAt);
