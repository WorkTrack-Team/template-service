namespace Template.Application.Features.Templates.Commands.ApproveTemplate;

/// <summary>
/// Команда для утверждения версии шаблона.
/// </summary>
public sealed record ApproveTemplateCommand(
    Guid TemplateId,
    int VersionNumber,
    Guid ReviewedBy,
    string? Notes = null,
    int? Rating = null)
    : IRequest<Result<ApproveTemplateResponse>>;
