using System.Text.Json;

namespace Template.Api.Endpoints.Templates.Requests;

/// <summary>
/// Запрос на создание шаблона.
/// </summary>
internal sealed record CreateTemplateRequest
{
    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; init; }

    /// <summary>
    /// Тип шаблона (Workspace, Project, Workflow, Board и т.д.).
    /// </summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>
    /// Название шаблона.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Описание шаблона (опционально).
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Контент шаблона в формате JSON.
    /// </summary>
    public JsonDocument Content { get; init; } = null!;

    /// <summary>
    /// Метаданные шаблона (опционально).
    /// </summary>
    public Dictionary<string, object>? Metadata { get; init; }

    /// <summary>
    /// Настройки шаблона (опционально).
    /// </summary>
    public Dictionary<string, object>? Settings { get; init; }
}
