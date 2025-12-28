using Ardalis.GuardClauses;
using Ardalis.Result;
using Microsoft.Extensions.Logging;
using Template.Domain.Entities;
using Template.Domain.Interfaces;
using Template.Domain.ValueObjects;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.ServiceFoundation.Time;

namespace Template.Application.Features.Templates.Commands.ApproveTemplate;

/// <summary>
/// Обработчик команды утверждения версии шаблона.
/// </summary>
public sealed class ApproveTemplateCommandHandler(
    ITemplateBundleRepository templateRepository,
    ITemplateVersionRepository versionRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    ILogger<ApproveTemplateCommandHandler> logger)
    : IRequestHandler<ApproveTemplateCommand, Result<ApproveTemplateResponse>>
{
    private readonly ITemplateBundleRepository _templateRepository = Guard.Against.Null(templateRepository);
    private readonly ITemplateVersionRepository _versionRepository = Guard.Against.Null(versionRepository);
    private readonly IUnitOfWork _unitOfWork = Guard.Against.Null(unitOfWork);
    private readonly IDateTimeProvider _dateTimeProvider = Guard.Against.Null(dateTimeProvider);
    private readonly ILogger<ApproveTemplateCommandHandler> _logger = Guard.Against.Null(logger);

    /// <inheritdoc />
    public async Task<Result<ApproveTemplateResponse>> Handle(
        ApproveTemplateCommand request,
        CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.Default(request.TemplateId);
        Guard.Against.Default(request.ReviewedBy);

        _logger.LogInformation("Утверждение версии {VersionNumber} шаблона {TemplateId}", request.VersionNumber, request.TemplateId);

        try
        {
            TemplateBundle? template = await _templateRepository.GetByIdAsync(request.TemplateId, cancellationToken)
                .ConfigureAwait(false);

            if (template is null)
            {
                _logger.LogWarning("Шаблон {TemplateId} не найден", request.TemplateId);
                return Result<ApproveTemplateResponse>.NotFound($"Шаблон с ID {request.TemplateId} не найден.");
            }

            var versionNumber = VersionNumber.FromInt(request.VersionNumber);
            TemplateVersion? version = await _versionRepository.GetByVersionNumberAsync(
                request.TemplateId,
                versionNumber,
                cancellationToken).ConfigureAwait(false);

            if (version is null)
            {
                _logger.LogWarning("Версия {VersionNumber} шаблона {TemplateId} не найдена", request.VersionNumber, request.TemplateId);
                return Result<ApproveTemplateResponse>.NotFound($"Версия {request.VersionNumber} шаблона {request.TemplateId} не найдена.");
            }

            // Валидация рейтинга выполняется в Domain методе Approve
            version.Approve(request.ReviewedBy, request.Notes, request.Rating, _dateTimeProvider);

            _versionRepository.Update(version);
            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            _logger.LogInformation("Версия {VersionNumber} шаблона {TemplateId} успешно утверждена", request.VersionNumber, request.TemplateId);

            return Result<ApproveTemplateResponse>.Success(new ApproveTemplateResponse(
                version.Id,
                request.TemplateId,
                version.VersionNumber.Value,
                version.Status.Name,
                version.ReviewedAt!.Value));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Невозможно утвердить версию: {Message}", ex.Message);
            return Result<ApproveTemplateResponse>.Invalid(new ValidationError
            {
                Identifier = nameof(request.VersionNumber),
                ErrorMessage = ex.Message,
            });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Некорректные данные для утверждения: {Message}", ex.Message);
            return Result<ApproveTemplateResponse>.Invalid(new ValidationError
            {
                Identifier = nameof(request.Rating),
                ErrorMessage = ex.Message,
            });
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogWarning(ex, "Операция утверждения была отменена");
            throw;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Неожиданная ошибка при утверждении версии");
            return Result<ApproveTemplateResponse>.Error("Внутренняя ошибка при обработке запроса");
        }
    }
}
