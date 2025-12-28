using FluentValidation;

namespace Template.Application.Features.Templates.Commands.PublishTemplate;

/// <summary>
/// Валидатор для команды публикации версии шаблона.
/// </summary>
public sealed class PublishTemplateCommandValidator : AbstractValidator<PublishTemplateCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="PublishTemplateCommandValidator"/>.
    /// </summary>
    public PublishTemplateCommandValidator()
    {
        RuleFor(x => x.TemplateId)
            .NotEmpty()
            .WithMessage("Идентификатор шаблона обязателен для заполнения.");

        RuleFor(x => x.VersionNumber)
            .GreaterThan(0)
            .WithMessage("Номер версии должен быть больше нуля.");

        RuleFor(x => x.PublishedBy)
            .NotEmpty()
            .WithMessage("Идентификатор пользователя обязателен для заполнения.");

        RuleFor(x => x.ReleaseNotes)
            .MaximumLength(2000)
            .WithMessage("Заметки о релизе не должны превышать 2000 символов.")
            .When(x => !string.IsNullOrWhiteSpace(x.ReleaseNotes));
    }
}
