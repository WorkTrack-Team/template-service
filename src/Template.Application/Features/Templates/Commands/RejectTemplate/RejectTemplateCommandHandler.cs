using Ardalis.GuardClauses;
using Ardalis.Result;
using Microsoft.Extensions.Logging;
using Template.Domain.Entities;
using Template.Domain.Interfaces;
using Template.Domain.ValueObjects;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.ServiceFoundation.Time;

namespace Template.Application.Features.Templates.Commands.RejectTemplate;

/// <summary>
/// Обработчик команды отклонения версии шаблона.
/// </summary>
public sealed class RejectTemplateCommandHandler(
    ITemplateBundleRepository templateRepository,
    ITemplateVersionRepository versionRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    ILogger<RejectTemplateCommandHandler> logger)
    : IRequestHandler<RejectTemplateCommand, Result<RejectTemplateResponse>>
{
    private readonly ITemplateBundleRepository _templateRepository = Guard.Against.Null(templateRepository);
    private readonly ITemplateVersionRepository _versionRepository = Guard.Against.Null(versionRepository);
    private readonly IUnitOfWork _unitOfWork = Guard.Against.Null(unitOfWork);
    private readonly IDateTimeProvider _dateTimeProvider = Guard.Against.Null(dateTimeProvider);
    private readonly ILogger<RejectTemplateCommandHandler> _logger = Guard.Against.Null(logger);

    /// <inheritdoc />
    public async Task<Result<RejectTemplateResponse>> Handle(
        RejectTemplateCommand request,
        CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.Default(request.TemplateId);
        Guard.Against.Default(request.ReviewedBy);
        Guard.Against.NullOrWhiteSpace(request.Reason);

        _logger.LogInformation("Отклонение версии {VersionNumber} шаблона {TemplateId}", request.VersionNumber, request.TemplateId);

        try
        {
            TemplateBundle? template = await _templateRepository.GetByIdAsync(request.TemplateId, cancellationToken)
                .ConfigureAwait(false);

            if (template is null)
            {
                _logger.LogWarning("Шаблон {TemplateId} не найден", request.TemplateId);
                return Result<RejectTemplateResponse>.NotFound($"Шаблон с ID {request.TemplateId} не найден.");
            }

            var versionNumber = VersionNumber.FromInt(request.VersionNumber);
            TemplateVersion? version = await _versionRepository.GetByVersionNumberAsync(
                request.TemplateId,
                versionNumber,
                cancellationToken).ConfigureAwait(false);

            if (version is null)
            {
                _logger.LogWarning("Версия {VersionNumber} шаблона {TemplateId} не найдена", request.VersionNumber, request.TemplateId);
                return Result<RejectTemplateResponse>.NotFound($"Версия {request.VersionNumber} шаблона {request.TemplateId} не найдена.");
            }

            version.Reject(request.ReviewedBy, request.Reason, request.Notes, _dateTimeProvider);

            _versionRepository.Update(version);
            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            _logger.LogInformation("Версия {VersionNumber} шаблона {TemplateId} успешно отклонена", request.VersionNumber, request.TemplateId);

            return Result<RejectTemplateResponse>.Success(new RejectTemplateResponse(
                version.Id,
                request.TemplateId,
                version.VersionNumber.Value,
                version.Status.Name,
                version.StatusReason!,
                version.ReviewedAt!.Value));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Невозможно отклонить версию: {Message}", ex.Message);
            return Result<RejectTemplateResponse>.Invalid(new ValidationError
            {
                Identifier = nameof(request.VersionNumber),
                ErrorMessage = ex.Message,
            });
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogWarning(ex, "Операция отклонения была отменена");
            throw;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Неожиданная ошибка при отклонении версии");
            return Result<RejectTemplateResponse>.Error("Внутренняя ошибка при обработке запроса");
        }
    }
}
