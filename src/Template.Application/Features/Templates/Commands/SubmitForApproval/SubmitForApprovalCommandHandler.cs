using Ardalis.GuardClauses;
using Ardalis.Result;
using Microsoft.Extensions.Logging;
using Template.Domain.Entities;
using Template.Domain.Interfaces;
using Template.Domain.ValueObjects;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.ServiceFoundation.Time;

namespace Template.Application.Features.Templates.Commands.SubmitForApproval;

/// <summary>
/// Обработчик команды отправки версии на ревью.
/// </summary>
public sealed class SubmitForApprovalCommandHandler(
    ITemplateBundleRepository templateRepository,
    ITemplateVersionRepository versionRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    ILogger<SubmitForApprovalCommandHandler> logger)
    : IRequestHandler<SubmitForApprovalCommand, Result<SubmitForApprovalResponse>>
{
    private readonly ITemplateBundleRepository _templateRepository = Guard.Against.Null(templateRepository);
    private readonly ITemplateVersionRepository _versionRepository = Guard.Against.Null(versionRepository);
    private readonly IUnitOfWork _unitOfWork = Guard.Against.Null(unitOfWork);
    private readonly IDateTimeProvider _dateTimeProvider = Guard.Against.Null(dateTimeProvider);
    private readonly ILogger<SubmitForApprovalCommandHandler> _logger = Guard.Against.Null(logger);

    /// <inheritdoc />
    public async Task<Result<SubmitForApprovalResponse>> Handle(
        SubmitForApprovalCommand request,
        CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.Default(request.TemplateId);
        Guard.Against.Default(request.SubmittedBy);

        _logger.LogInformation("Отправка версии {VersionNumber} шаблона {TemplateId} на ревью", request.VersionNumber, request.TemplateId);

        try
        {
            TemplateBundle? template = await _templateRepository.GetByIdAsync(request.TemplateId, cancellationToken)
                .ConfigureAwait(false);

            if (template is null)
            {
                _logger.LogWarning("Шаблон {TemplateId} не найден", request.TemplateId);
                return Result<SubmitForApprovalResponse>.NotFound($"Шаблон с ID {request.TemplateId} не найден.");
            }

            var versionNumber = VersionNumber.FromInt(request.VersionNumber);
            TemplateVersion? version = await _versionRepository.GetByVersionNumberAsync(
                request.TemplateId,
                versionNumber,
                cancellationToken).ConfigureAwait(false);

            if (version is null)
            {
                _logger.LogWarning("Версия {VersionNumber} шаблона {TemplateId} не найдена", request.VersionNumber, request.TemplateId);
                return Result<SubmitForApprovalResponse>.NotFound($"Версия {request.VersionNumber} шаблона {request.TemplateId} не найдена.");
            }

            version.SubmitForReview(request.SubmittedBy, request.Comment, _dateTimeProvider);

            _versionRepository.Update(version);
            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            _logger.LogInformation("Версия {VersionNumber} шаблона {TemplateId} успешно отправлена на ревью", request.VersionNumber, request.TemplateId);

            return Result<SubmitForApprovalResponse>.Success(new SubmitForApprovalResponse(
                version.Id,
                request.TemplateId,
                version.VersionNumber.Value,
                version.Status.Name,
                version.SubmittedAt!.Value));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Невозможно отправить версию на ревью: {Message}", ex.Message);
            return Result<SubmitForApprovalResponse>.Invalid(new ValidationError
            {
                Identifier = nameof(request.VersionNumber),
                ErrorMessage = ex.Message,
            });
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogWarning(ex, "Операция отправки на ревью была отменена");
            throw;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Неожиданная ошибка при отправке версии на ревью");
            return Result<SubmitForApprovalResponse>.Error("Внутренняя ошибка при обработке запроса");
        }
    }
}
