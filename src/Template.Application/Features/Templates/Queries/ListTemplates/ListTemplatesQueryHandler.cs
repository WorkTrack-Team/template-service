using Ardalis.GuardClauses;
using Ardalis.Result;
using Microsoft.Extensions.Logging;
using Template.Application.Features.Templates.Queries.GetTemplate;
using Template.Domain.Entities;
using Template.Domain.Interfaces;

namespace Template.Application.Features.Templates.Queries.ListTemplates;

/// <summary>
/// Обработчик запроса списка шаблонов.
/// </summary>
public sealed class ListTemplatesQueryHandler(
    ITemplateBundleRepository templateRepository,
    ILogger<ListTemplatesQueryHandler> logger)
    : IRequestHandler<ListTemplatesQuery, Result<ListTemplatesResponse>>
{
    private readonly ITemplateBundleRepository _templateRepository = Guard.Against.Null(templateRepository);
    private readonly ILogger<ListTemplatesQueryHandler> _logger = Guard.Against.Null(logger);

    /// <inheritdoc />
    public async Task<Result<ListTemplatesResponse>> Handle(
        ListTemplatesQuery request,
        CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);

        _logger.LogInformation(
            "Получение списка шаблонов для tenant {TenantId}, skip: {Skip}, take: {Take}",
            request.TenantId,
            request.Skip,
            request.Take);

        try
        {
            IReadOnlyList<TemplateBundle> templates = await _templateRepository.GetPagedAsync(
                request.TenantId,
                request.Skip,
                request.Take,
                cancellationToken).ConfigureAwait(false);

            int totalCount = await _templateRepository.GetCountAsync(
                request.TenantId,
                cancellationToken).ConfigureAwait(false);

            var dtos = templates.Select(t => new TemplateDto(
                t.Id,
                t.TenantId,
                t.Type.Name,
                t.Name.Value,
                t.Description,
                t.LatestVersion.Value,
                t.PublishedVersion?.Value,
                t.UsageCount,
                t.AverageRating,
                t.LastUsedAt,
                t.CreatedAt,
                t.UpdatedAt)).ToList();

            return Result<ListTemplatesResponse>.Success(new ListTemplatesResponse(
                dtos,
                totalCount,
                request.Skip,
                request.Take));
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogWarning(ex, "Операция получения списка шаблонов была отменена");
            throw;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Неожиданная ошибка при получении списка шаблонов");
            return Result<ListTemplatesResponse>.Error("Внутренняя ошибка при обработке запроса");
        }
    }
}
