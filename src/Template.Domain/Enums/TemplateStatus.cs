using Ardalis.SmartEnum;

namespace Template.Domain.Enums;

/// <summary>
/// Статус версии шаблона в workflow.
/// </summary>
public sealed class TemplateStatus : SmartEnum<TemplateStatus>
{
    /// <summary>
    /// Черновик - редактируемый.
    /// </summary>
    public static readonly TemplateStatus Draft = new (nameof(Draft), 0);

    /// <summary>
    /// Ожидает ревью.
    /// </summary>
    public static readonly TemplateStatus PendingReview = new (nameof(PendingReview), 1);

    /// <summary>
    /// Утвержден.
    /// </summary>
    public static readonly TemplateStatus Approved = new (nameof(Approved), 2);

    /// <summary>
    /// Отклонен.
    /// </summary>
    public static readonly TemplateStatus Rejected = new (nameof(Rejected), 3);

    /// <summary>
    /// Опубликован.
    /// </summary>
    public static readonly TemplateStatus Published = new (nameof(Published), 4);

    /// <summary>
    /// Устарел (deprecated).
    /// </summary>
    public static readonly TemplateStatus Deprecated = new (nameof(Deprecated), 5);

    /// <summary>
    /// Выведен из эксплуатации.
    /// </summary>
    public static readonly TemplateStatus Retired = new (nameof(Retired), 6);

    /// <summary>
    /// Архивирован.
    /// </summary>
    public static readonly TemplateStatus Archived = new (nameof(Archived), 7);

    private TemplateStatus(string name, int value)
        : base(name, value)
    {
    }
}
