using FluentValidation;

namespace Template.Application.Features.Templates.Commands.SubmitForApproval;

/// <summary>
/// Валидатор для команды отправки версии на ревью.
/// </summary>
public sealed class SubmitForApprovalCommandValidator : AbstractValidator<SubmitForApprovalCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="SubmitForApprovalCommandValidator"/>.
    /// </summary>
    public SubmitForApprovalCommandValidator()
    {
        RuleFor(x => x.TemplateId)
            .NotEmpty()
            .WithMessage("Идентификатор шаблона обязателен для заполнения.");

        RuleFor(x => x.VersionNumber)
            .GreaterThan(0)
            .WithMessage("Номер версии должен быть больше нуля.");

        RuleFor(x => x.SubmittedBy)
            .NotEmpty()
            .WithMessage("Идентификатор пользователя обязателен для заполнения.");

        RuleFor(x => x.Comment)
            .MaximumLength(1000)
            .WithMessage("Комментарий не должен превышать 1000 символов.")
            .When(x => !string.IsNullOrWhiteSpace(x.Comment));
    }
}
