using System.Text;
using System.Text.Json;
using Template.Domain.DomainEvents;
using Template.Domain.Enums;
using Template.Domain.Specifications;
using Template.Domain.States;
using Template.Domain.ValueObjects;
using WorkTrack.Data.Domain;

namespace Template.Domain.Entities;

/// <summary>
/// Версия шаблона (immutable после публикации).
/// </summary>
public sealed class TemplateVersion : IHasDomainEvents, IAuditableEntity
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>
    /// Создает новую версию шаблона.
    /// </summary>
    /// <param name="id">Уникальный идентификатор версии.</param>
    /// <param name="templateBundleId">ID шаблона.</param>
    /// <param name="versionNumber">Номер версии.</param>
    /// <param name="content">JSON контент шаблона.</param>
    /// <param name="contentHash">Хэш контента.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public TemplateVersion(
        Guid id,
        Guid templateBundleId,
        VersionNumber versionNumber,
        JsonDocument content,
        ContentHash contentHash,
        IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.Default(id);
        Guard.Against.Default(templateBundleId);
        Guard.Against.Null(versionNumber);
        Guard.Against.Null(content);
        Guard.Against.Null(contentHash);

        Id = id;
        TemplateBundleId = templateBundleId;
        VersionNumber = versionNumber;
        Content = content;
        ContentHash = contentHash;
        ContentSize = Encoding.UTF8.GetByteCount(content.RootElement.GetRawText());
        Status = TemplateStatus.Draft;
        CreatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        UpdatedAt = CreatedAt;

        AddDomainEvent(new DomainEvents.TemplateVersionCreatedEvent(Id, TemplateBundleId, versionNumber.Value, CreatedAt));
    }

    /// <summary>
    /// Конструктор для EF Core.
    /// </summary>
    private TemplateVersion()
    {
        VersionNumber = VersionNumber.First();
        ContentHash = ContentHash.FromString("0000000000000000000000000000000000000000000000000000000000000000");
        Status = TemplateStatus.Draft;
    }

    /// <summary>
    /// Уникальный идентификатор версии.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// ID шаблона (Template Bundle).
    /// </summary>
    public Guid TemplateBundleId { get; private set; }

    /// <summary>
    /// Номер версии.
    /// </summary>
    public VersionNumber VersionNumber { get; private set; }

    /// <summary>
    /// JSON контент шаблона.
    /// </summary>
    public JsonDocument Content { get; private set; } = null!;

    /// <summary>
    /// Хэш контента (SHA256).
    /// </summary>
    public ContentHash ContentHash { get; private set; }

    /// <summary>
    /// Размер контента в байтах.
    /// </summary>
    public long ContentSize { get; private set; }

    /// <summary>
    /// Статус версии.
    /// </summary>
    public TemplateStatus Status { get; private set; }

    /// <summary>
    /// Причина изменения статуса.
    /// </summary>
    public string? StatusReason { get; private set; }

    /// <summary>
    /// Дата отправки на ревью.
    /// </summary>
    public DateTime? SubmittedAt { get; private set; }

    /// <summary>
    /// ID пользователя, отправившего на ревью.
    /// </summary>
    public Guid? SubmittedBy { get; private set; }

    /// <summary>
    /// Комментарий при отправке на ревью.
    /// </summary>
    public string? SubmittedComment { get; private set; }

    /// <summary>
    /// Дата ревью.
    /// </summary>
    public DateTime? ReviewedAt { get; private set; }

    /// <summary>
    /// ID пользователя, выполнившего ревью.
    /// </summary>
    public Guid? ReviewedBy { get; private set; }

    /// <summary>
    /// Заметки ревьюера.
    /// </summary>
    public string? ReviewNotes { get; private set; }

    /// <summary>
    /// Рейтинг (1-5).
    /// </summary>
    public int? Rating { get; private set; }

    /// <summary>
    /// Дата публикации.
    /// </summary>
    public DateTime? PublishedAt { get; private set; }

    /// <summary>
    /// ID пользователя, опубликовавшего версию.
    /// </summary>
    public Guid? PublishedBy { get; private set; }

    /// <summary>
    /// Заметки о релизе.
    /// </summary>
    public string? ReleaseNotes { get; private set; }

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
    /// Доменные события (явная реализация интерфейса).
    /// </summary>
    IReadOnlyCollection<IDomainEvent> IHasDomainEvents.DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Очищает доменные события (явная реализация интерфейса).
    /// </summary>
    void IHasDomainEvents.ClearDomainEvents() => _domainEvents.Clear();

    /// <summary>
    /// Отправляет версию на ревью (State Pattern).
    /// </summary>
    /// <param name="submittedBy">ID пользователя.</param>
    /// <param name="comment">Комментарий.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    /// <exception cref="InvalidOperationException">Если версия не в статусе Draft.</exception>
    public void SubmitForReview(Guid submittedBy, string? comment = null, IDateTimeProvider? dateTimeProvider = null)
    {
        ITemplateVersionState state = TemplateVersionStateFactory.CreateState(Status);
        state.SubmitForReview(this, submittedBy, comment, dateTimeProvider);
    }

    /// <summary>
    /// Утверждает версию (State Pattern).
    /// </summary>
    /// <param name="reviewedBy">ID ревьюера.</param>
    /// <param name="notes">Заметки ревьюера.</param>
    /// <param name="rating">Рейтинг (1-5).</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    /// <exception cref="InvalidOperationException">Если версия не в статусе PendingReview.</exception>
    /// <exception cref="ArgumentException">Если рейтинг вне допустимого диапазона.</exception>
    public void Approve(Guid reviewedBy, string? notes = null, int? rating = null, IDateTimeProvider? dateTimeProvider = null)
    {
        ITemplateVersionState state = TemplateVersionStateFactory.CreateState(Status);
        state.Approve(this, reviewedBy, notes, rating, dateTimeProvider);
    }

    /// <summary>
    /// Отклоняет версию (State Pattern).
    /// </summary>
    /// <param name="reviewedBy">ID ревьюера.</param>
    /// <param name="reason">Причина отклонения.</param>
    /// <param name="notes">Заметки ревьюера.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void Reject(Guid reviewedBy, string reason, string? notes = null, IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.NullOrWhiteSpace(reason);
        ITemplateVersionState state = TemplateVersionStateFactory.CreateState(Status);
        state.Reject(this, reviewedBy, reason, notes, dateTimeProvider);
    }

    /// <summary>
    /// Публикует версию (State Pattern).
    /// </summary>
    /// <param name="publishedBy">ID пользователя.</param>
    /// <param name="releaseNotes">Заметки о релизе.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    /// <exception cref="InvalidOperationException">Если версия не в статусе Approved.</exception>
    public void Publish(Guid publishedBy, string? releaseNotes = null, IDateTimeProvider? dateTimeProvider = null)
    {
        ITemplateVersionState state = TemplateVersionStateFactory.CreateState(Status);
        state.Publish(this, publishedBy, releaseNotes, dateTimeProvider);
    }

    /// <summary>
    /// Устанавливает статус версии (внутренний метод для State Pattern).
    /// </summary>
    /// <param name="newStatus">Новый статус версии.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    internal void SetStatus(TemplateStatus newStatus, IDateTimeProvider? dateTimeProvider = null)
    {
        Status = newStatus;
        UpdatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
    }

    /// <summary>
    /// Устанавливает данные отправки на ревью (внутренний метод для State Pattern).
    /// </summary>
    /// <param name="submittedBy">ID пользователя, отправившего на ревью.</param>
    /// <param name="comment">Комментарий при отправке на ревью.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    internal void SetSubmitted(Guid submittedBy, string? comment, IDateTimeProvider? dateTimeProvider = null)
    {
        SubmittedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        SubmittedBy = submittedBy;
        SubmittedComment = comment;
        UpdatedAt = SubmittedAt;

        AddDomainEvent(new DomainEvents.TemplateVersionSubmittedForReviewEvent(Id, TemplateBundleId, VersionNumber.Value, SubmittedAt!.Value));
    }

    /// <summary>
    /// Устанавливает данные ревью (внутренний метод для State Pattern).
    /// </summary>
    /// <param name="reviewedBy">ID пользователя, выполнившего ревью.</param>
    /// <param name="notes">Заметки при ревью.</param>
    /// <param name="rating">Рейтинг версии.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    internal void SetReviewed(Guid reviewedBy, string? notes, int? rating, IDateTimeProvider? dateTimeProvider = null)
    {
        ReviewedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        ReviewedBy = reviewedBy;
        ReviewNotes = notes;
        Rating = rating;
        UpdatedAt = ReviewedAt;

        AddDomainEvent(new DomainEvents.TemplateVersionApprovedEvent(Id, TemplateBundleId, VersionNumber.Value, ReviewedAt!.Value));
    }

    /// <summary>
    /// Устанавливает данные отклонения (внутренний метод для State Pattern).
    /// </summary>
    /// <param name="reviewedBy">ID пользователя, отклонившего версию.</param>
    /// <param name="reason">Причина отклонения.</param>
    /// <param name="notes">Заметки при отклонении.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    internal void SetRejected(Guid reviewedBy, string reason, string? notes, IDateTimeProvider? dateTimeProvider = null)
    {
        StatusReason = reason;
        ReviewedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        ReviewedBy = reviewedBy;
        ReviewNotes = notes;
        UpdatedAt = ReviewedAt;

        AddDomainEvent(new DomainEvents.TemplateVersionRejectedEvent(Id, TemplateBundleId, VersionNumber.Value, reason, ReviewedAt!.Value));
    }

    /// <summary>
    /// Устанавливает данные публикации (внутренний метод для State Pattern).
    /// </summary>
    /// <param name="publishedBy">ID пользователя, опубликовавшего версию.</param>
    /// <param name="releaseNotes">Заметки о релизе.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    internal void SetPublished(Guid publishedBy, string? releaseNotes, IDateTimeProvider? dateTimeProvider = null)
    {
        PublishedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        PublishedBy = publishedBy;
        ReleaseNotes = releaseNotes;
        UpdatedAt = PublishedAt;

        AddDomainEvent(new DomainEvents.TemplateVersionPublishedEvent(Id, TemplateBundleId, VersionNumber.Value, PublishedAt!.Value));
    }

    /// <summary>
    /// Добавляет доменное событие.
    /// </summary>
    /// <param name="domainEvent">Доменное событие для добавления.</param>
    private void AddDomainEvent(IDomainEvent domainEvent) =>
        _domainEvents.Add(domainEvent);
}
