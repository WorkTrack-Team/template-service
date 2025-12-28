using System.Text.Json;

namespace Template.Application.Features.Templates.Commands.CreateTemplate;

/// <summary>
/// Команда для создания нового шаблона.
/// </summary>
public sealed record CreateTemplateCommand(
    Guid TenantId,
    string Type,
    string Name,
    string? Description,
    JsonDocument Content,
    Dictionary<string, object>? Metadata = null,
    Dictionary<string, object>? Settings = null)
    : IRequest<Result<CreateTemplateResponse>>;
