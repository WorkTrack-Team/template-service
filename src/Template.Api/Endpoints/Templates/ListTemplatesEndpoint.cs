namespace Template.Api.Endpoints.Templates;

using Ardalis.GuardClauses;

using FastEndpoints;

using MediatR;

using Template.Api.Endpoints.Templates.Requests;
using Template.Api.Endpoints.Templates.Responses;
using Template.Application.Features.Templates.Queries.GetTemplate;

using ApplicationListTemplatesQuery = Template.Application.Features.Templates.Queries.ListTemplates.ListTemplatesQuery;
using ApplicationListTemplatesResponse = Template.Application.Features.Templates.Queries.ListTemplates.ListTemplatesResponse;

/// <summary>
/// Endpoint для получения списка шаблонов.
/// </summary>
internal sealed class ListTemplatesEndpoint(ISender sender): Endpoint<ListTemplatesRequest, Responses.ListTemplatesResponse>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Get("/api/v1/templates");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Получить список шаблонов";
            s.Description = "Возвращает список шаблонов с пагинацией";
            s.Responses[200] = "Список шаблонов успешно получен";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(ListTemplatesRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var query = new ApplicationListTemplatesQuery(
            request.TenantId,
            request.Skip,
            request.Take);

        var result = await sender.Send(query, ct).ConfigureAwait(false);

        if (!result.IsSuccess)
        {
            HttpContext.Response.StatusCode = 400;
            await HttpContext.Response.WriteAsJsonAsync(
                result.Errors,
                ct).ConfigureAwait(false);
            return;
        }

        ApplicationListTemplatesResponse applicationResponse = result.Value;
        var response = new Responses.ListTemplatesResponse
        {
            Templates = applicationResponse.Templates.Select(t => new TemplateResponse
            {
                Id = t.Id,
                TenantId = t.TenantId,
                Type = t.Type,
                Name = t.Name,
                Description = t.Description,
                LatestVersion = t.LatestVersion,
                PublishedVersion = t.PublishedVersion,
                UsageCount = t.UsageCount,
                AverageRating = t.AverageRating,
                LastUsedAt = t.LastUsedAt,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt,
            }).ToList(),
            TotalCount = applicationResponse.TotalCount,
            Skip = applicationResponse.Skip,
            Take = applicationResponse.Take,
        };

        await Send.OkAsync(response, ct).ConfigureAwait(false);
    }
}
