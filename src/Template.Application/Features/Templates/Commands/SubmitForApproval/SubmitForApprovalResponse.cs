namespace Template.Application.Features.Templates.Commands.SubmitForApproval;

/// <summary>
/// Ответ на команду отправки версии на ревью.
/// </summary>
public sealed record SubmitForApprovalResponse(
    Guid VersionId,
    Guid TemplateId,
    int VersionNumber,
    string Status,
    DateTime SubmittedAt);
