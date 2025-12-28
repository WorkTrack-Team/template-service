namespace Template.Application.Features.Templates.Commands.DeleteTemplate;

/// <summary>
/// Команда для удаления шаблона (мягкое удаление).
/// </summary>
public sealed record DeleteTemplateCommand(Guid TemplateId)
    : IRequest<Result<DeleteTemplateResponse>>;
