using System.Text.Json;
using Template.Domain.Entities;
using Template.Domain.Enums;
using Template.Domain.ValueObjects;
using WorkTrack.ServiceFoundation.Time;

namespace Template.Domain.Builders;

/// <summary>
/// Builder для создания TemplateBundle (Builder Pattern).
/// </summary>
public sealed class TemplateBundleBuilder
{
    private Guid _id = Guid.NewGuid();
    private Guid _tenantId;
    private TemplateType? _type;
    private TemplateName? _name;
    private string? _description;
    private JsonDocument? _metadata;
    private JsonDocument? _settings;
    private IDateTimeProvider? _dateTimeProvider;

    /// <summary>
    /// Устанавливает ID шаблона.
    /// </summary>
    /// <param name="id">Уникальный идентификатор шаблона.</param>
    /// <returns>Экземпляр билдера для цепочки вызовов.</returns>
    public TemplateBundleBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    /// <summary>
    /// Устанавливает ID арендатора.
    /// </summary>
    /// <param name="tenantId">ID арендатора.</param>
    /// <returns>Экземпляр билдера для цепочки вызовов.</returns>
    public TemplateBundleBuilder WithTenantId(Guid tenantId)
    {
        _tenantId = tenantId;
        return this;
    }

    /// <summary>
    /// Устанавливает тип шаблона.
    /// </summary>
    /// <param name="type">Тип шаблона.</param>
    /// <returns>Экземпляр билдера для цепочки вызовов.</returns>
    public TemplateBundleBuilder WithType(TemplateType type)
    {
        _type = type;
        return this;
    }

    /// <summary>
    /// Устанавливает название шаблона.
    /// </summary>
    /// <param name="name">Название шаблона.</param>
    /// <returns>Экземпляр билдера для цепочки вызовов.</returns>
    public TemplateBundleBuilder WithName(TemplateName name)
    {
        _name = name;
        return this;
    }

    /// <summary>
    /// Устанавливает название шаблона из строки.
    /// </summary>
    /// <param name="name">Название шаблона в виде строки.</param>
    /// <returns>Экземпляр билдера для цепочки вызовов.</returns>
    public TemplateBundleBuilder WithName(string name)
    {
        _name = TemplateName.FromString(name);
        return this;
    }

    /// <summary>
    /// Устанавливает описание шаблона.
    /// </summary>
    /// <param name="description">Описание шаблона.</param>
    /// <returns>Экземпляр билдера для цепочки вызовов.</returns>
    public TemplateBundleBuilder WithDescription(string? description)
    {
        _description = description;
        return this;
    }

    /// <summary>
    /// Устанавливает метаданные шаблона.
    /// </summary>
    /// <param name="metadata">Метаданные шаблона.</param>
    /// <returns>Экземпляр билдера для цепочки вызовов.</returns>
    public TemplateBundleBuilder WithMetadata(JsonDocument? metadata)
    {
        _metadata = metadata;
        return this;
    }

    /// <summary>
    /// Устанавливает настройки шаблона.
    /// </summary>
    /// <param name="settings">Настройки шаблона.</param>
    /// <returns>Экземпляр билдера для цепочки вызовов.</returns>
    public TemplateBundleBuilder WithSettings(JsonDocument? settings)
    {
        _settings = settings;
        return this;
    }

    /// <summary>
    /// Устанавливает провайдер времени.
    /// </summary>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    /// <returns>Экземпляр билдера для цепочки вызовов.</returns>
    public TemplateBundleBuilder WithDateTimeProvider(IDateTimeProvider? dateTimeProvider)
    {
        _dateTimeProvider = dateTimeProvider;
        return this;
    }

    /// <summary>
    /// Создает TemplateBundle.
    /// </summary>
    /// <returns>Экземпляр TemplateBundle.</returns>
    /// <exception cref="InvalidOperationException">Если не указаны обязательные параметры.</exception>
    public TemplateBundle Build()
    {
        if (_tenantId == Guid.Empty)
        {
            throw new InvalidOperationException("TenantId is required");
        }

        if (_type == null)
        {
            throw new InvalidOperationException("Type is required");
        }

        if (_name == null)
        {
            throw new InvalidOperationException("Name is required");
        }

        return new TemplateBundle(
            _id,
            _tenantId,
            _type,
            _name,
            _description,
            _metadata,
            _settings,
            _dateTimeProvider);
    }
}
