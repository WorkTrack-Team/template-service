namespace Template.Api.Endpoints.Templates;

using Ardalis.GuardClauses;

using FastEndpoints;

using MediatR;

using Template.Api.Endpoints.Templates.Requests;
using Template.Api.Endpoints.Templates.Responses;

using ApplicationCreateTemplateResponse = Template.Application.Features.Templates.Commands.CreateTemplate.CreateTemplateResponse;
using ApplicationCreateTemplateCommand = Template.Application.Features.Templates.Commands.CreateTemplate.CreateTemplateCommand;

/// <summary>
/// Endpoint для создания шаблона.
/// </summary>
internal sealed class CreateTemplateEndpoint(ISender sender): Endpoint<CreateTemplateRequest, Responses.CreateTemplateResponse>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Post("/api/v1/templates");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Создать новый шаблон";
            s.Description = "Создает новый шаблон с указанными параметрами";
            s.Responses[200] = "Шаблон успешно создан";
            s.Responses[400] = "Некорректные данные запроса";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(CreateTemplateRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var command = new ApplicationCreateTemplateCommand(
            request.TenantId,
            request.Type,
            request.Name,
            request.Description,
            request.Content,
            request.Metadata,
            request.Settings);

        var result = await sender.Send(command, ct).ConfigureAwait(false);

        if (!result.IsSuccess)
        {
            HttpContext.Response.StatusCode = 400;
            await HttpContext.Response.WriteAsJsonAsync(
                result.Errors,
                ct).ConfigureAwait(false);
            return;
        }

        ApplicationCreateTemplateResponse applicationResponse = result.Value;
        var response = new Responses.CreateTemplateResponse
        {
            TemplateId = applicationResponse.TemplateId,
            TenantId = applicationResponse.TenantId,
            Type = applicationResponse.Type,
            Name = applicationResponse.Name,
            LatestVersion = applicationResponse.LatestVersion,
            CreatedAt = applicationResponse.CreatedAt,
        };

        await Send.OkAsync(response, ct).ConfigureAwait(false);
    }
}
