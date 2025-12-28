using Ardalis.SharedKernel;

namespace Template.Domain.DomainEvents;

/// <summary>
/// Доменное событие создания шаблона.
/// </summary>
public sealed class TemplateBundleCreatedEvent : DomainEventBase
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="TemplateBundleCreatedEvent"/>.
    /// </summary>
    /// <param name="templateId">ID шаблона.</param>
    /// <param name="tenantId">ID арендатора.</param>
    /// <param name="type">Тип шаблона.</param>
    /// <param name="name">Название шаблона.</param>
    /// <param name="createdAt">Дата создания.</param>
    public TemplateBundleCreatedEvent(Guid templateId, Guid tenantId, string type, string name, DateTime createdAt)
    {
        TemplateId = templateId;
        TenantId = tenantId;
        Type = type;
        Name = name;
        CreatedAt = createdAt;
    }

    /// <summary>
    /// ID шаблона.
    /// </summary>
    public Guid TemplateId { get; }

    /// <summary>
    /// ID арендатора.
    /// </summary>
    public Guid TenantId { get; }

    /// <summary>
    /// Тип шаблона.
    /// </summary>
    public string Type { get; }

    /// <summary>
    /// Название шаблона.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Дата создания.
    /// </summary>
    public DateTime CreatedAt { get; }
}
