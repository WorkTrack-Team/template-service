namespace Template.Api.Endpoints.Templates.Responses;

/// <summary>
/// Ответ со списком шаблонов.
/// </summary>
internal sealed record ListTemplatesResponse
{
    /// <summary>
    /// Список шаблонов.
    /// </summary>
    public IReadOnlyList<TemplateResponse> Templates { get; init; } = Array.Empty<TemplateResponse>();

    /// <summary>
    /// Общее количество шаблонов.
    /// </summary>
    public int TotalCount { get; init; }

    /// <summary>
    /// Количество пропущенных записей.
    /// </summary>
    public int Skip { get; init; }

    /// <summary>
    /// Количество возвращенных записей.
    /// </summary>
    public int Take { get; init; }
}
