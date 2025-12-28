using FluentValidation;

namespace Template.Application.Features.Templates.Commands.ApproveTemplate;

/// <summary>
/// Валидатор для команды утверждения версии шаблона.
/// </summary>
public sealed class ApproveTemplateCommandValidator : AbstractValidator<ApproveTemplateCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="ApproveTemplateCommandValidator"/>.
    /// </summary>
    public ApproveTemplateCommandValidator()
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

        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5)
            .WithMessage("Рейтинг должен быть от 1 до 5.")
            .When(x => x.Rating.HasValue);

        RuleFor(x => x.Notes)
            .MaximumLength(2000)
            .WithMessage("Заметки не должны превышать 2000 символов.")
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}
