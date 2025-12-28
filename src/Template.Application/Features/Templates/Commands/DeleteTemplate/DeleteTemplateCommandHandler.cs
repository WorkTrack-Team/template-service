using Ardalis.GuardClauses;
using Ardalis.Result;
using Mapster;
using Microsoft.Extensions.Logging;
using Template.Contracts.Events;
using Template.Domain.Entities;
using Template.Domain.Interfaces;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Events;
using WorkTrack.ServiceFoundation.Time;

namespace Template.Application.Features.Templates.Commands.DeleteTemplate;

/// <summary>
/// Обработчик команды удаления шаблона.
/// </summary>
public sealed class DeleteTemplateCommandHandler(
    ITemplateBundleRepository templateRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    IIntegrationEventPublisher eventPublisher,
    ILogger<DeleteTemplateCommandHandler> logger)
    : IRequestHandler<DeleteTemplateCommand, Result<DeleteTemplateResponse>>
{
    private readonly ITemplateBundleRepository _templateRepository = Guard.Against.Null(templateRepository);
    private readonly IUnitOfWork _unitOfWork = Guard.Against.Null(unitOfWork);
    private readonly IDateTimeProvider _dateTimeProvider = Guard.Against.Null(dateTimeProvider);
    private readonly IIntegrationEventPublisher _eventPublisher = Guard.Against.Null(eventPublisher);
    private readonly ILogger<DeleteTemplateCommandHandler> _logger = Guard.Against.Null(logger);

    /// <inheritdoc />
    public async Task<Result<DeleteTemplateResponse>> Handle(
        DeleteTemplateCommand request,
        CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.Default(request.TemplateId);

        _logger.LogInformation("Удаление шаблона {TemplateId}", request.TemplateId);

        try
        {
            TemplateBundle? template = await _templateRepository.GetByIdAsync(request.TemplateId, cancellationToken)
                .ConfigureAwait(false);

            if (template is null)
            {
                _logger.LogWarning("Шаблон {TemplateId} не найден", request.TemplateId);
                return Result<DeleteTemplateResponse>.NotFound($"Шаблон с ID {request.TemplateId} не найден.");
            }

            if (template.IsDeleted)
            {
                _logger.LogWarning("Шаблон {TemplateId} уже удален", request.TemplateId);
                return Result<DeleteTemplateResponse>.Invalid(new ValidationError
                {
                    Identifier = nameof(request.TemplateId),
                    ErrorMessage = "Шаблон уже удален.",
                });
            }

            template.Delete(_dateTimeProvider);

            // Публикуем интеграционное событие
            // Используем Mapster для маппинга из доменной сущности в интеграционное событие
            var integrationEvent = template.Adapt<TemplateDeletedIntegrationEvent>();
            await _eventPublisher.PublishAsync(integrationEvent, cancellationToken).ConfigureAwait(false);

            _templateRepository.Update(template);
            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            _logger.LogInformation("Шаблон {TemplateId} успешно удален", request.TemplateId);

            return Result<DeleteTemplateResponse>.Success(new DeleteTemplateResponse(
                template.Id,
                template.DeletedAt!.Value));
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogWarning(ex, "Операция удаления была отменена");
            throw;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Неожиданная ошибка при удалении шаблона");
            return Result<DeleteTemplateResponse>.Error("Внутренняя ошибка при обработке запроса");
        }
    }
}
