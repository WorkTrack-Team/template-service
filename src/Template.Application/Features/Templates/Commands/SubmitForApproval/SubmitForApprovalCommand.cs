namespace Template.Application.Features.Templates.Commands.SubmitForApproval;

/// <summary>
/// Команда для отправки версии шаблона на ревью.
/// </summary>
public sealed record SubmitForApprovalCommand(
    Guid TemplateId,
    int VersionNumber,
    Guid SubmittedBy,
    string? Comment = null)
    : IRequest<Result<SubmitForApprovalResponse>>;
