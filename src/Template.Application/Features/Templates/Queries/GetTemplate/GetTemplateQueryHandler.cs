using Ardalis.GuardClauses;
using Ardalis.Result;
using Microsoft.Extensions.Logging;

using Template.Domain.Entities;
using Template.Domain.Interfaces;

namespace Template.Application.Features.Templates.Queries.GetTemplate;

/// <summary>
/// Обработчик запроса получения шаблона.
/// </summary>
public sealed class GetTemplateQueryHandler(
    ITemplateBundleRepository templateRepository,
    ILogger<GetTemplateQueryHandler> logger)
    : IRequestHandler<GetTemplateQuery, Result<TemplateDto?>>
{
    private readonly ITemplateBundleRepository _templateRepository = Guard.Against.Null(templateRepository);
    private readonly ILogger<GetTemplateQueryHandler> _logger = Guard.Against.Null(logger);

    /// <inheritdoc />
    public async Task<Result<TemplateDto?>> Handle(
        GetTemplateQuery request,
        CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);

        _logger.LogInformation("Получение шаблона {TemplateId}", request.TemplateId);

        try
        {
            TemplateBundle? template = await _templateRepository.GetByIdAsync(request.TemplateId, cancellationToken)
                .ConfigureAwait(false);

            if (template is null)
            {
                return Result<TemplateDto?>.NotFound();
            }

            var dto = new TemplateDto(
                template.Id,
                template.TenantId,
                template.Type.Name,
                template.Name.Value,
                template.Description,
                template.LatestVersion.Value,
                template.PublishedVersion?.Value,
                template.UsageCount,
                template.AverageRating,
                template.LastUsedAt,
                template.CreatedAt,
                template.UpdatedAt);

            return Result<TemplateDto?>.Success(dto);
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogWarning(ex, "Операция получения шаблона была отменена");
            throw;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Неожиданная ошибка при получении шаблона");
            return Result<TemplateDto?>.Error("Внутренняя ошибка при обработке запроса");
        }
    }
}
