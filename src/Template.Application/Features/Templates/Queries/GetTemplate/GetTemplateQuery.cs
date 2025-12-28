namespace Template.Application.Features.Templates.Queries.GetTemplate;

/// <summary>
/// Запрос для получения шаблона по идентификатору.
/// </summary>
public sealed record GetTemplateQuery(Guid TemplateId)
    : IRequest<Result<TemplateDto?>>;
