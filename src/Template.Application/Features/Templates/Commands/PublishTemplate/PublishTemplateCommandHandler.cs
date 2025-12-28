using Ardalis.GuardClauses;
using Ardalis.Result;
using Microsoft.Extensions.Logging;
using Template.Contracts.Events;
using Template.Domain.Entities;
using Template.Domain.Interfaces;
using Template.Domain.ValueObjects;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Events;
using WorkTrack.ServiceFoundation.Time;

namespace Template.Application.Features.Templates.Commands.PublishTemplate;

/// <summary>
/// Обработчик команды публикации версии шаблона.
/// </summary>
public sealed class PublishTemplateCommandHandler(
    ITemplateBundleRepository templateRepository,
    ITemplateVersionRepository versionRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    IIntegrationEventPublisher eventPublisher,
    ILogger<PublishTemplateCommandHandler> logger)
    : IRequestHandler<PublishTemplateCommand, Result<PublishTemplateResponse>>
{
    private readonly ITemplateBundleRepository _templateRepository = Guard.Against.Null(templateRepository);
    private readonly ITemplateVersionRepository _versionRepository = Guard.Against.Null(versionRepository);
    private readonly IUnitOfWork _unitOfWork = Guard.Against.Null(unitOfWork);
    private readonly IDateTimeProvider _dateTimeProvider = Guard.Against.Null(dateTimeProvider);
    private readonly IIntegrationEventPublisher _eventPublisher = Guard.Against.Null(eventPublisher);
    private readonly ILogger<PublishTemplateCommandHandler> _logger = Guard.Against.Null(logger);

    /// <inheritdoc />
    public async Task<Result<PublishTemplateResponse>> Handle(
        PublishTemplateCommand request,
        CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.Default(request.TemplateId);
        Guard.Against.Default(request.PublishedBy);

        _logger.LogInformation("Публикация версии {VersionNumber} шаблона {TemplateId}", request.VersionNumber, request.TemplateId);

        try
        {
            TemplateBundle? template = await _templateRepository.GetByIdAsync(request.TemplateId, cancellationToken)
                .ConfigureAwait(false);

            if (template is null)
            {
                _logger.LogWarning("Шаблон {TemplateId} не найден", request.TemplateId);
                return Result<PublishTemplateResponse>.NotFound($"Шаблон с ID {request.TemplateId} не найден.");
            }

            var versionNumber = VersionNumber.FromInt(request.VersionNumber);
            TemplateVersion? version = await _versionRepository.GetByVersionNumberAsync(
                request.TemplateId,
                versionNumber,
                cancellationToken).ConfigureAwait(false);

            if (version is null)
            {
                _logger.LogWarning("Версия {VersionNumber} шаблона {TemplateId} не найдена", request.VersionNumber, request.TemplateId);
                return Result<PublishTemplateResponse>.NotFound($"Версия {request.VersionNumber} шаблона {request.TemplateId} не найдена.");
            }

            version.Publish(request.PublishedBy, request.ReleaseNotes, _dateTimeProvider);

            // Обновляем TemplateBundle
            template.PublishVersion(versionNumber, _dateTimeProvider);
            template.UpdateLatestVersion(versionNumber, _dateTimeProvider);

            _versionRepository.Update(version);
            _templateRepository.Update(template);
            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            // Публикуем интеграционное событие
            var integrationEvent = new TemplatePublishedIntegrationEvent(
                template.Id,
                template.TenantId,
                template.Type.Name,
                template.Name.Value,
                versionNumber.Value,
                version.PublishedAt!.Value);

            await _eventPublisher.PublishAsync(integrationEvent, cancellationToken).ConfigureAwait(false);

            _logger.LogInformation("Версия {VersionNumber} шаблона {TemplateId} успешно опубликована", request.VersionNumber, request.TemplateId);

            return Result<PublishTemplateResponse>.Success(new PublishTemplateResponse(
                version.Id,
                request.TemplateId,
                version.VersionNumber.Value,
                version.Status.Name,
                version.PublishedAt!.Value));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Невозможно опубликовать версию: {Message}", ex.Message);
            return Result<PublishTemplateResponse>.Invalid(new ValidationError
            {
                Identifier = nameof(request.VersionNumber),
                ErrorMessage = ex.Message,
            });
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogWarning(ex, "Операция публикации была отменена");
            throw;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Неожиданная ошибка при публикации версии");
            return Result<PublishTemplateResponse>.Error("Внутренняя ошибка при обработке запроса");
        }
    }
}
