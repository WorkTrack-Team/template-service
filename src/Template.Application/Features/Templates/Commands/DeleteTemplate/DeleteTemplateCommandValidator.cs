using FluentValidation;

namespace Template.Application.Features.Templates.Commands.DeleteTemplate;

/// <summary>
/// Валидатор для команды удаления шаблона.
/// </summary>
public sealed class DeleteTemplateCommandValidator : AbstractValidator<DeleteTemplateCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="DeleteTemplateCommandValidator"/>.
    /// </summary>
    public DeleteTemplateCommandValidator()
    {
        RuleFor(x => x.TemplateId)
            .NotEmpty()
            .WithMessage("Идентификатор шаблона обязателен для заполнения.");
    }
}
