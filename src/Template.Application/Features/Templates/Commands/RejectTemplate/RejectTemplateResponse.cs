namespace Template.Application.Features.Templates.Commands.RejectTemplate;

/// <summary>
/// Ответ на команду отклонения версии шаблона.
/// </summary>
public sealed record RejectTemplateResponse(
    Guid VersionId,
    Guid TemplateId,
    int VersionNumber,
    string Status,
    string Reason,
    DateTime ReviewedAt);
