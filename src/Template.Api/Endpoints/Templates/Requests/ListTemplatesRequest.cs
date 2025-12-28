namespace Template.Api.Endpoints.Templates.Requests;

/// <summary>
/// Запрос на получение списка шаблонов.
/// </summary>
internal sealed record ListTemplatesRequest
{
    /// <summary>
    /// Идентификатор арендатора для фильтрации (опционально).
    /// </summary>
    public Guid? TenantId { get; init; }

    /// <summary>
    /// Количество пропускаемых записей (для пагинации).
    /// </summary>
    public int Skip { get; init; } = 0;

    /// <summary>
    /// Количество записей для возврата (для пагинации).
    /// </summary>
    public int Take { get; init; } = 50;
}
