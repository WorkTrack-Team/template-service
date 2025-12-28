using System.Text.Json;

using Ardalis.GuardClauses;
using Mapster;

using Microsoft.Extensions.Logging;
using Template.Contracts.Events;
using Template.Domain.Entities;
using Template.Domain.Enums;
using Template.Domain.Interfaces;
using Template.Domain.Services;
using Template.Domain.ValueObjects;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Events;
using WorkTrack.ServiceFoundation.Time;

namespace Template.Application.Features.Templates.Commands.CreateTemplate;

/// <summary>
/// Обработчик команды создания шаблона.
/// </summary>
public sealed class CreateTemplateCommandHandler(
    ITemplateBundleRepository templateRepository,
    ITemplateVersionRepository versionRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    IIntegrationEventPublisher eventPublisher,
    ITemplateFactory templateFactory,
    IValueObjectFactory valueObjectFactory,
    ILogger<CreateTemplateCommandHandler> logger)
    : IRequestHandler<CreateTemplateCommand, Result<CreateTemplateResponse>>
{
    private readonly ITemplateBundleRepository _templateRepository = Guard.Against.Null(templateRepository);
    private readonly ITemplateVersionRepository _versionRepository = Guard.Against.Null(versionRepository);
    private readonly IUnitOfWork _unitOfWork = Guard.Against.Null(unitOfWork);
    private readonly IDateTimeProvider _dateTimeProvider = Guard.Against.Null(dateTimeProvider);
    private readonly IIntegrationEventPublisher _eventPublisher = Guard.Against.Null(eventPublisher);
    private readonly ITemplateFactory _templateFactory = Guard.Against.Null(templateFactory);
    private readonly IValueObjectFactory _valueObjectFactory = Guard.Against.Null(valueObjectFactory);
    private readonly ILogger<CreateTemplateCommandHandler> _logger = Guard.Against.Null(logger);

    /// <inheritdoc />
    public async Task<Result<CreateTemplateResponse>> Handle(
        CreateTemplateCommand request,
        CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);

        _logger.LogInformation("Создание шаблона: {Name} для tenant {TenantId}", request.Name, request.TenantId);

        try
        {
            // Создаем Value Objects через фабрику
            TemplateType templateType;
            try
            {
                templateType = _valueObjectFactory.CreateTemplateType(request.Type);
            }
            catch (ArgumentException ex)
            {
                return Result<CreateTemplateResponse>.Invalid(new ValidationError
                {
                    Identifier = nameof(request.Type),
                    ErrorMessage = ex.Message,
                });
            }

            TemplateName templateName;
            try
            {
                templateName = _valueObjectFactory.CreateTemplateName(request.Name);
            }
            catch (ArgumentException ex)
            {
                return Result<CreateTemplateResponse>.Invalid(new ValidationError
                {
                    Identifier = nameof(request.Name),
                    ErrorMessage = ex.Message,
                });
            }

            VersionNumber versionNumber = _valueObjectFactory.CreateFirstVersion();
            ContentHash contentHash = _valueObjectFactory.CreateContentHash(request.Content);

            // Создаем JsonDocument для метаданных и настроек через фабрику
            // Используем pattern matching для проверки
            JsonDocument? metadataDoc = request.Metadata is { Count: > 0 }
                ? _valueObjectFactory.CreateJsonDocument(request.Metadata)
                : null;
            JsonDocument? settingsDoc = request.Settings is { Count: > 0 }
                ? _valueObjectFactory.CreateJsonDocument(request.Settings)
                : null;

            // Создаем Template Bundle через фабрику
            var templateId = Guid.NewGuid();
            TemplateBundle templateBundle = _templateFactory.Create(
                templateId,
                request.TenantId,
                templateType,
                templateName,
                request.Description,
                metadataDoc,
                settingsDoc,
                _dateTimeProvider);

            // Создаем первую версию через агрегат (Aggregate Root паттерн)
            var versionId = Guid.NewGuid();
            TemplateVersion templateVersion = templateBundle.CreateVersion(
                versionId,
                versionNumber,
                request.Content,
                contentHash,
                _dateTimeProvider);

            // Сохраняем (версия уже добавлена в агрегат через CreateVersion, сохранится автоматически через Cascade)
            await _templateRepository.AddAsync(templateBundle, cancellationToken).ConfigureAwait(false);

            // Явно добавляем версию в репозиторий для гарантии отслеживания EF Core
            await _versionRepository.AddAsync(templateVersion, cancellationToken).ConfigureAwait(false);

            // Сохраняем изменения в БД (включая доменные события)
            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            // Публикуем интеграционное событие (Outbox Pattern через CAP)
            // Используем Mapster для маппинга из доменной сущности в интеграционное событие
            var integrationEvent = templateBundle.Adapt<TemplateCreatedIntegrationEvent>();
            await _eventPublisher.PublishAsync(integrationEvent, cancellationToken).ConfigureAwait(false);

            _logger.LogInformation("Шаблон {TemplateId} успешно создан", templateId);

            return Result<CreateTemplateResponse>.Success(new CreateTemplateResponse(
                templateId,
                request.TenantId,
                templateType.Name,
                templateName.Value,
                versionNumber.Value,
                templateBundle.CreatedAt));
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogWarning(ex, "Операция создания шаблона была отменена");
            throw;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Неожиданная ошибка при создании шаблона");
            return Result<CreateTemplateResponse>.Error("Внутренняя ошибка при обработке запроса");
        }
    }
}
