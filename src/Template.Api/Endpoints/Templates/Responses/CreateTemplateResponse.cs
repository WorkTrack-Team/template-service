namespace Template.Api.Endpoints.Templates.Responses;

/// <summary>
/// Ответ на создание шаблона.
/// </summary>
internal sealed record CreateTemplateResponse
{
    /// <summary>
    /// Идентификатор созданного шаблона.
    /// </summary>
    public Guid TemplateId { get; init; }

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
    /// Номер последней версии.
    /// </summary>
    public int LatestVersion { get; init; }

    /// <summary>
    /// Дата создания.
    /// </summary>
    public DateTime CreatedAt { get; init; }
}
