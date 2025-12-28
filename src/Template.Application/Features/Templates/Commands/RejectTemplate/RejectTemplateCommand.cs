namespace Template.Application.Features.Templates.Commands.RejectTemplate;

/// <summary>
/// Команда для отклонения версии шаблона.
/// </summary>
public sealed record RejectTemplateCommand(
    Guid TemplateId,
    int VersionNumber,
    Guid ReviewedBy,
    string Reason,
    string? Notes = null)
    : IRequest<Result<RejectTemplateResponse>>;
