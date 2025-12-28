using Template.Application.Features.Templates.Queries.GetTemplate;

namespace Template.Application.Features.Templates.Queries.ListTemplates;

/// <summary>
/// Ответ на запрос списка шаблонов.
/// </summary>
public sealed record ListTemplatesResponse(
    IReadOnlyList<TemplateDto> Templates,
    int TotalCount,
    int Skip,
    int Take);
