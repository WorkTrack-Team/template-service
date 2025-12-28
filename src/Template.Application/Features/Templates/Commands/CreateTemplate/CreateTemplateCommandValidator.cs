using FluentValidation;

namespace Template.Application.Features.Templates.Commands.CreateTemplate;

/// <summary>
/// Валидатор команды создания шаблона.
/// </summary>
public sealed class CreateTemplateCommandValidator : AbstractValidator<CreateTemplateCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="CreateTemplateCommandValidator"/>.
    /// </summary>
    public CreateTemplateCommandValidator()
    {
        RuleFor(x => x.TenantId)
            .NotEmpty()
            .WithMessage("TenantId обязателен.");

        RuleFor(x => x.Type)
            .NotEmpty()
            .WithMessage("Тип шаблона обязателен.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(255)
            .WithMessage("Название шаблона обязательно и не должно превышать 255 символов.");

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .When(x => x.Description != null)
            .WithMessage("Описание не должно превышать 1000 символов.");

        RuleFor(x => x.Content)
            .NotNull()
            .WithMessage("Контент шаблона обязателен.");
    }
}
