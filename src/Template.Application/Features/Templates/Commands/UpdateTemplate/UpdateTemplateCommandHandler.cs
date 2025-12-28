using System.Text.Json;
using Ardalis.GuardClauses;
using Ardalis.Result;
using Mapster;
using Microsoft.Extensions.Logging;
using Template.Contracts.Events;
using Template.Domain.Entities;
using Template.Domain.Interfaces;
using Template.Domain.ValueObjects;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Events;
using WorkTrack.ServiceFoundation.Time;

namespace Template.Application.Features.Templates.Commands.UpdateTemplate;

/// <summary>
/// Обработчик команды обновления шаблона.
/// </summary>
public sealed class UpdateTemplateCommandHandler(
    ITemplateBundleRepository templateRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    IIntegrationEventPublisher eventPublisher,
    ILogger<UpdateTemplateCommandHandler> logger)
    : IRequestHandler<UpdateTemplateCommand, Result<UpdateTemplateResponse>>
{
    private readonly ITemplateBundleRepository _templateRepository = Guard.Against.Null(templateRepository);
    private readonly IUnitOfWork _unitOfWork = Guard.Against.Null(unitOfWork);
    private readonly IDateTimeProvider _dateTimeProvider = Guard.Against.Null(dateTimeProvider);
    private readonly IIntegrationEventPublisher _eventPublisher = Guard.Against.Null(eventPublisher);
    private readonly ILogger<UpdateTemplateCommandHandler> _logger = Guard.Against.Null(logger);

    /// <inheritdoc />
    public async Task<Result<UpdateTemplateResponse>> Handle(
        UpdateTemplateCommand request,
        CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.Default(request.TemplateId);

        _logger.LogInformation("Обновление шаблона {TemplateId}", request.TemplateId);

        try
        {
            TemplateBundle? template = await _templateRepository.GetByIdAsync(request.TemplateId, cancellationToken)
                .ConfigureAwait(false);

            if (template is null)
            {
                _logger.LogWarning("Шаблон {TemplateId} не найден", request.TemplateId);
                return Result<UpdateTemplateResponse>.NotFound($"Шаблон с ID {request.TemplateId} не найден.");
            }

            // Обновляем название, если указано
            // Используем pattern matching
            if (request.Name is { Length: > 0 } name)
            {
                try
                {
                    var templateName = TemplateName.FromString(name);
                    template.UpdateName(templateName, _dateTimeProvider);
                }
                catch (ArgumentException ex)
                {
                    return Result<UpdateTemplateResponse>.Invalid(new ValidationError
                    {
                        Identifier = nameof(request.Name),
                        ErrorMessage = ex.Message,
                    });
                }
                catch (InvalidOperationException ex)
                {
                    return Result<UpdateTemplateResponse>.Invalid(new ValidationError
                    {
                        Identifier = nameof(request.Name),
                        ErrorMessage = ex.Message,
                    });
                }
            }

            // Обновляем описание, если указано
            if (request.Description is not null)
            {
                template.UpdateDescription(request.Description, _dateTimeProvider);
            }

            // Обновляем метаданные, если указаны (используем pattern matching)
            if (request.Metadata is { Count: > 0 } metadata)
            {
                string metadataJson = JsonSerializer.Serialize(metadata);
                var metadataDoc = JsonDocument.Parse(metadataJson);
                template.UpdateMetadata(metadataDoc, _dateTimeProvider);
            }

            // Обновляем настройки, если указаны (используем pattern matching)
            if (request.Settings is { Count: > 0 } settings)
            {
                string settingsJson = JsonSerializer.Serialize(settings);
                var settingsDoc = JsonDocument.Parse(settingsJson);
                template.UpdateSettings(settingsDoc, _dateTimeProvider);
            }

            _templateRepository.Update(template);

            // Публикуем интеграционное событие
            // Используем Mapster для маппинга из доменной сущности в интеграционное событие
            var integrationEvent = template.Adapt<TemplateUpdatedIntegrationEvent>();
            await _eventPublisher.PublishAsync(integrationEvent, cancellationToken).ConfigureAwait(false);

            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            _logger.LogInformation("Шаблон {TemplateId} успешно обновлен", request.TemplateId);

            return Result<UpdateTemplateResponse>.Success(new UpdateTemplateResponse(
                template.Id,
                template.Name.Value,
                template.Description,
                template.UpdatedAt ?? template.CreatedAt));
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogWarning(ex, "Операция обновления шаблона была отменена");
            throw;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Неожиданная ошибка при обновлении шаблона");
            return Result<UpdateTemplateResponse>.Error("Внутренняя ошибка при обработке запроса");
        }
    }
}
