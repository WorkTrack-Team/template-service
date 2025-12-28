using System.Text.Json;
using Template.Domain.DomainEvents;
using Template.Domain.Enums;
using Template.Domain.ValueObjects;
using WorkTrack.Data.Domain;
using WorkTrack.ServiceFoundation.Time;

namespace Template.Domain.Entities;

/// <summary>
/// Агрегат шаблона (Template Bundle).
/// </summary>
public sealed class TemplateBundle : IHasDomainEvents, IAuditableEntity, ISoftDeletable
{
    private readonly List<IDomainEvent> _domainEvents = [];
    private readonly List<TemplateVersion> _versions = [];

    /// <summary>
    /// Создает новый шаблон.
    /// </summary>
    /// <param name="id">Уникальный идентификатор.</param>
    /// <param name="tenantId">ID арендатора.</param>
    /// <param name="type">Тип шаблона.</param>
    /// <param name="name">Название шаблона.</param>
    /// <param name="description">Описание шаблона.</param>
    /// <param name="metadata">Метаданные шаблона.</param>
    /// <param name="settings">Настройки шаблона.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public TemplateBundle(
        Guid id,
        Guid tenantId,
        TemplateType type,
        TemplateName name,
        string? description = null,
        JsonDocument? metadata = null,
        JsonDocument? settings = null,
        IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.Default(id);
        Guard.Against.Default(tenantId);
        Guard.Against.Null(type);
        Guard.Against.Null(name);

        Id = id;
        TenantId = tenantId;
        Type = type;
        Name = name;
        Description = description;
        Metadata = metadata ?? JsonDocument.Parse("{}");
        Settings = settings ?? JsonDocument.Parse("{}");
        LatestVersion = VersionNumber.First();
        UsageCount = 0;
        IsDeleted = false;
        CreatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        UpdatedAt = CreatedAt;

        AddDomainEvent(new DomainEvents.TemplateBundleCreatedEvent(Id, TenantId, Type.Name, Name.Value, CreatedAt));
    }

    /// <summary>
    /// Конструктор для EF Core.
    /// </summary>
    private TemplateBundle()
    {
        Type = TemplateType.Workspace;
        Name = TemplateName.FromString("Default");
        Metadata = JsonDocument.Parse("{}");
        Settings = JsonDocument.Parse("{}");
        LatestVersion = VersionNumber.First();
    }

    /// <summary>
    /// Уникальный идентификатор шаблона.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// ID арендатора.
    /// </summary>
    public Guid TenantId { get; private set; }

    /// <summary>
    /// Тип шаблона.
    /// </summary>
    public TemplateType Type { get; private set; }

    /// <summary>
    /// Название шаблона.
    /// </summary>
    public TemplateName Name { get; private set; }

    /// <summary>
    /// Описание шаблона.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Метаданные шаблона.
    /// </summary>
    public JsonDocument Metadata { get; private set; } = null!;

    /// <summary>
    /// Настройки шаблона.
    /// </summary>
    public JsonDocument Settings { get; private set; } = null!;

    /// <summary>
    /// Последняя версия шаблона.
    /// </summary>
    public VersionNumber LatestVersion { get; private set; }

    /// <summary>
    /// Опубликованная версия шаблона.
    /// </summary>
    public VersionNumber? PublishedVersion { get; private set; }

    /// <summary>
    /// Количество использований.
    /// </summary>
    public int UsageCount { get; private set; }

    /// <summary>
    /// Средний рейтинг.
    /// </summary>
    /// <remarks>Устанавливается EF Core при загрузке из БД.</remarks>
    public decimal? AverageRating { get; init; }

    /// <summary>
    /// Дата последнего использования.
    /// </summary>
    /// <remarks>Устанавливается EF Core при загрузке из БД.</remarks>
    public DateTime? LastUsedAt { get; init; }

    /// <summary>
    /// Версии шаблона.
    /// </summary>
    public IReadOnlyCollection<TemplateVersion> Versions => _versions.AsReadOnly();

    /// <summary>
    /// ID пользователя, который создал запись.
    /// </summary>
    public Guid? CreatedBy { get; set; }

    /// <summary>
    /// Дата и время создания записи.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// ID пользователя, который последним обновил запись.
    /// </summary>
    public Guid? UpdatedBy { get; set; }

    /// <summary>
    /// Дата и время последнего обновления.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Флаг мягкого удаления.
    /// </summary>
    public bool IsDeleted { get; set; }

    /// <summary>
    /// Дата и время удаления.
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// Доменные события (явная реализация интерфейса).
    /// </summary>
    IReadOnlyCollection<IDomainEvent> IHasDomainEvents.DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Очищает доменные события (явная реализация интерфейса).
    /// </summary>
    void IHasDomainEvents.ClearDomainEvents() => _domainEvents.Clear();

    /// <summary>
    /// Обновляет название шаблона.
    /// </summary>
    /// <param name="name">Новое название.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    /// <exception cref="InvalidOperationException">Если шаблон опубликован и нельзя модифицировать.</exception>
    public void UpdateName(TemplateName name, IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.Null(name);

        // Бизнес-правило: нельзя изменять название опубликованного шаблона без специальных прав
        if (PublishedVersion != null && Name.Value != name.Value)
        {
            throw new InvalidOperationException("Нельзя изменить название опубликованного шаблона");
        }

        string oldName = Name.Value;
        Name = name;
        UpdatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;

        if (oldName != name.Value)
        {
            AddDomainEvent(new DomainEvents.TemplateBundleUpdatedEvent(Id, Name.Value, UpdatedAt!.Value));
        }
    }

    /// <summary>
    /// Обновляет описание шаблона.
    /// </summary>
    /// <param name="description">Новое описание.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void UpdateDescription(string? description, IDateTimeProvider? dateTimeProvider = null)
    {
        string? oldDescription = Description;
        Description = description;
        UpdatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;

        if (oldDescription != description)
        {
            AddDomainEvent(new DomainEvents.TemplateBundleUpdatedEvent(Id, Name.Value, UpdatedAt!.Value));
        }
    }

    /// <summary>
    /// Обновляет метаданные шаблона.
    /// </summary>
    /// <param name="metadata">Новые метаданные.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void UpdateMetadata(JsonDocument metadata, IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.Null(metadata);
        Metadata = metadata;
        UpdatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        AddDomainEvent(new TemplateBundleUpdatedEvent(Id, Name.Value, UpdatedAt!.Value));
    }

    /// <summary>
    /// Обновляет настройки шаблона.
    /// </summary>
    /// <param name="settings">Новые настройки.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void UpdateSettings(JsonDocument settings, IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.Null(settings);
        Settings = settings;
        UpdatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        AddDomainEvent(new TemplateBundleUpdatedEvent(Id, Name.Value, UpdatedAt!.Value));
    }

    /// <summary>
    /// Обновляет последнюю версию шаблона.
    /// </summary>
    /// <param name="version">Номер версии.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void UpdateLatestVersion(VersionNumber version, IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.Null(version);
        LatestVersion = version;
        UpdatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
    }

    /// <summary>
    /// Публикует версию шаблона.
    /// </summary>
    /// <param name="version">Номер версии.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void PublishVersion(VersionNumber version, IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.Null(version);
        PublishedVersion = version;
        UpdatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        AddDomainEvent(new DomainEvents.TemplateBundlePublishedEvent(Id, version.Value, UpdatedAt!.Value));
    }

    /// <summary>
    /// Удаляет шаблон (мягкое удаление).
    /// </summary>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void Delete(IDateTimeProvider? dateTimeProvider = null)
    {
        IsDeleted = true;
        DeletedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        UpdatedAt = DeletedAt;
        AddDomainEvent(new DomainEvents.TemplateBundleDeletedEvent(Id, DeletedAt!.Value));
    }

    /// <summary>
    /// Создает новую версию шаблона (Aggregate Root паттерн).
    /// </summary>
    /// <param name="versionId">ID версии.</param>
    /// <param name="versionNumber">Номер версии.</param>
    /// <param name="content">JSON контент шаблона.</param>
    /// <param name="contentHash">Хэш контента.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    /// <returns>Созданная версия шаблона.</returns>
    /// <exception cref="InvalidOperationException">Если версия уже существует.</exception>
    public TemplateVersion CreateVersion(
        Guid versionId,
        VersionNumber versionNumber,
        JsonDocument content,
        ContentHash contentHash,
        IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.Default(versionId);
        Guard.Against.Null(versionNumber);
        Guard.Against.Null(content);
        Guard.Against.Null(contentHash);

        // Проверка инварианта агрегата: версия не должна существовать
        if (_versions.Any(v => v.VersionNumber == versionNumber))
        {
            throw new InvalidOperationException($"Версия {versionNumber.Value} уже существует для шаблона {Id}");
        }

        // Создаем версию
        var templateVersion = new TemplateVersion(
            versionId,
            Id,
            versionNumber,
            content,
            contentHash,
            dateTimeProvider);

        // Добавляем в коллекцию версий
        _versions.Add(templateVersion);

        // Обновляем последнюю версию
        UpdateLatestVersion(versionNumber, dateTimeProvider);

        return templateVersion;
    }

    /// <summary>
    /// Получает версию по номеру.
    /// </summary>
    /// <param name="versionNumber">Номер версии.</param>
    /// <returns>Версия шаблона или null, если не найдена.</returns>
    public TemplateVersion? GetVersion(VersionNumber versionNumber)
    {
        Guard.Against.Null(versionNumber);
        return _versions.FirstOrDefault(v => v.VersionNumber == versionNumber);
    }

    /// <summary>
    /// Проверяет наличие версии.
    /// </summary>
    /// <param name="versionNumber">Номер версии.</param>
    /// <returns>True, если версия существует.</returns>
    public bool HasVersion(VersionNumber versionNumber)
    {
        Guard.Against.Null(versionNumber);
        return _versions.Any(v => v.VersionNumber == versionNumber);
    }

    /// <summary>
    /// Добавляет доменное событие.
    /// </summary>
    /// <param name="domainEvent">Доменное событие для добавления.</param>
    private void AddDomainEvent(IDomainEvent domainEvent) =>
        _domainEvents.Add(domainEvent);
}
