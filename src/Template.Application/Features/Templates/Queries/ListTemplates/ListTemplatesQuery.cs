namespace Template.Application.Features.Templates.Queries.ListTemplates;

/// <summary>
/// Запрос для получения списка шаблонов с пагинацией.
/// </summary>
public sealed record ListTemplatesQuery(
    Guid? TenantId = null,
    int Skip = 0,
    int Take = 50)
    : IRequest<Result<ListTemplatesResponse>>;
