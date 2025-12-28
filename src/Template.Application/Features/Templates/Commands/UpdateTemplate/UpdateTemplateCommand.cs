using System.Text.Json;

namespace Template.Application.Features.Templates.Commands.UpdateTemplate;

/// <summary>
/// Команда для обновления шаблона.
/// </summary>
public sealed record UpdateTemplateCommand(
    Guid TemplateId,
    string? Name = null,
    string? Description = null,
    Dictionary<string, object>? Metadata = null,
    Dictionary<string, object>? Settings = null)
    : IRequest<Result<UpdateTemplateResponse>>;
