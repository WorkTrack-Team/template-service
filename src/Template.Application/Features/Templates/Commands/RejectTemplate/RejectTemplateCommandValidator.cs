using FluentValidation;

namespace Template.Application.Features.Templates.Commands.RejectTemplate;

/// <summary>
/// Валидатор для команды отклонения версии шаблона.
/// </summary>
public sealed class RejectTemplateCommandValidator : AbstractValidator<RejectTemplateCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="RejectTemplateCommandValidator"/>.
    /// </summary>
    public RejectTemplateCommandValidator()
    {
        RuleFor(x => x.TemplateId)
            .NotEmpty()
            .WithMessage("Идентификатор шаблона обязателен для заполнения.");

        RuleFor(x => x.VersionNumber)
            .GreaterThan(0)
            .WithMessage("Номер версии должен быть больше нуля.");

        RuleFor(x => x.ReviewedBy)
            .NotEmpty()
            .WithMessage("Идентификатор ревьюера обязателен для заполнения.");

        RuleFor(x => x.Reason)
            .NotEmpty()
            .WithMessage("Причина отклонения обязательна для заполнения.")
            .MaximumLength(500)
            .WithMessage("Причина отклонения не должна превышать 500 символов.");

        RuleFor(x => x.Notes)
            .MaximumLength(2000)
            .WithMessage("Заметки не должны превышать 2000 символов.")
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}
