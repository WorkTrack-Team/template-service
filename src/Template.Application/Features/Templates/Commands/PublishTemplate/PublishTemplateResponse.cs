namespace Template.Application.Features.Templates.Commands.PublishTemplate;

/// <summary>
/// Ответ на команду публикации версии шаблона.
/// </summary>
public sealed record PublishTemplateResponse(
    Guid VersionId,
    Guid TemplateId,
    int VersionNumber,
    string Status,
    DateTime PublishedAt);
