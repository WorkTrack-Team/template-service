namespace Template.Api.Endpoints.Templates.Responses;

/// <summary>
/// Ответ с данными шаблона.
/// </summary>
internal sealed record TemplateResponse
{
    /// <summary>
    /// Идентификатор шаблона.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; init; }

    /// <summary>
    /// Тип шаблона.
    /// </summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>
    /// Название шаблона.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Описание шаблона.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Номер последней версии.
    /// </summary>
    public int LatestVersion { get; init; }

    /// <summary>
    /// Номер опубликованной версии (если есть).
    /// </summary>
    public int? PublishedVersion { get; init; }

    /// <summary>
    /// Количество использований.
    /// </summary>
    public int UsageCount { get; init; }

    /// <summary>
    /// Средний рейтинг.
    /// </summary>
    public decimal? AverageRating { get; init; }

    /// <summary>
    /// Дата последнего использования.
    /// </summary>
    public DateTime? LastUsedAt { get; init; }

    /// <summary>
    /// Дата создания.
    /// </summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Дата обновления.
    /// </summary>
    public DateTime? UpdatedAt { get; init; }
}
