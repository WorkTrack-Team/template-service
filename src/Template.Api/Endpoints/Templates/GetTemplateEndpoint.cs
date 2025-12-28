namespace Template.Api.Endpoints.Templates;

using Ardalis.GuardClauses;

using FastEndpoints;

using MediatR;

using Template.Api.Endpoints.Templates.Requests;
using Template.Api.Endpoints.Templates.Responses;
using Template.Application.Features.Templates.Queries.GetTemplate;

/// <summary>
/// Endpoint для получения шаблона по ID.
/// </summary>
internal sealed class GetTemplateEndpoint(ISender sender): Endpoint<GetTemplateRequest, TemplateResponse>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Get("/api/v1/templates/{templateId}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Получить шаблон по ID";
            s.Description = "Возвращает данные шаблона по указанному идентификатору";
            s.Responses[200] = "Шаблон найден";
            s.Responses[404] = "Шаблон не найден";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(GetTemplateRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var query = new GetTemplateQuery(request.TemplateId);

        var result = await sender.Send(query, ct).ConfigureAwait(false);

        if (!result.IsSuccess || result.Value is null)
        {
            await Send.NotFoundAsync(ct).ConfigureAwait(false);
            return;
        }

        var template = result.Value;
        var response = new TemplateResponse
        {
            Id = template.Id,
            TenantId = template.TenantId,
            Type = template.Type,
            Name = template.Name,
            Description = template.Description,
            LatestVersion = template.LatestVersion,
            PublishedVersion = template.PublishedVersion,
            UsageCount = template.UsageCount,
            AverageRating = template.AverageRating,
            LastUsedAt = template.LastUsedAt,
            CreatedAt = template.CreatedAt,
            UpdatedAt = template.UpdatedAt,
        };

        await Send.OkAsync(response, ct).ConfigureAwait(false);
    }
}
