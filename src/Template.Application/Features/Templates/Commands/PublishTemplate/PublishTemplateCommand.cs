namespace Template.Application.Features.Templates.Commands.PublishTemplate;

/// <summary>
/// Команда для публикации версии шаблона.
/// </summary>
public sealed record PublishTemplateCommand(
    Guid TemplateId,
    int VersionNumber,
    Guid PublishedBy,
    string? ReleaseNotes = null)
    : IRequest<Result<PublishTemplateResponse>>;
