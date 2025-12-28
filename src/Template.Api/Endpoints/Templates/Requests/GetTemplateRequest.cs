namespace Template.Api.Endpoints.Templates.Requests;

/// <summary>
/// Запрос на получение шаблона по ID.
/// </summary>
internal sealed record GetTemplateRequest
{
    /// <summary>
    /// Идентификатор шаблона.
    /// </summary>
    public Guid TemplateId { get; init; }
}
