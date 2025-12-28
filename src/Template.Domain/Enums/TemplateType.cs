using Ardalis.SmartEnum;

namespace Template.Domain.Enums;

/// <summary>
/// Тип шаблона.
/// </summary>
public sealed class TemplateType : SmartEnum<TemplateType>
{
    /// <summary>
    /// Preset для нового арендатора.
    /// </summary>
    public static readonly TemplateType TenantPreset = new (nameof(TenantPreset), 0);

    /// <summary>
    /// Шаблон рабочего пространства.
    /// </summary>
    public static readonly TemplateType Workspace = new (nameof(Workspace), 1);

    /// <summary>
    /// Шаблон проекта.
    /// </summary>
    public static readonly TemplateType Project = new (nameof(Project), 2);

    /// <summary>
    /// Шаблон workflow.
    /// </summary>
    public static readonly TemplateType Workflow = new (nameof(Workflow), 3);

    /// <summary>
    /// Шаблон доски.
    /// </summary>
    public static readonly TemplateType Board = new (nameof(Board), 4);

    /// <summary>
    /// Пакет автоматизаций.
    /// </summary>
    public static readonly TemplateType AutomationPack = new (nameof(AutomationPack), 5);

    /// <summary>
    /// Пакет уведомлений.
    /// </summary>
    public static readonly TemplateType NotificationPack = new (nameof(NotificationPack), 6);

    /// <summary>
    /// Шаблон отчета.
    /// </summary>
    public static readonly TemplateType Report = new (nameof(Report), 7);

    /// <summary>
    /// Шаблон дашборда.
    /// </summary>
    public static readonly TemplateType Dashboard = new (nameof(Dashboard), 8);

    /// <summary>
    /// Шаблон формы.
    /// </summary>
    public static readonly TemplateType Form = new (nameof(Form), 9);

    private TemplateType(string name, int value)
        : base(name, value)
    {
    }
}
