using FluentValidation;

namespace Template.Application.Features.Templates.Commands.UpdateTemplate;

/// <summary>
/// Валидатор для команды обновления шаблона.
/// </summary>
public sealed class UpdateTemplateCommandValidator : AbstractValidator<UpdateTemplateCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="UpdateTemplateCommandValidator"/>.
    /// </summary>
    public UpdateTemplateCommandValidator()
    {
        RuleFor(x => x.TemplateId)
            .NotEmpty()
            .WithMessage("Идентификатор шаблона обязателен для заполнения.");

        RuleFor(x => x.Name)
            .MaximumLength(255)
            .WithMessage("Название шаблона не должно превышать 255 символов.")
            .When(x => !string.IsNullOrWhiteSpace(x.Name));

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("Описание шаблона не должно превышать 1000 символов.")
            .When(x => x.Description != null);
    }
}
