using Template.Domain.Entities;

namespace Template.Domain.Interfaces;

/// <summary>
/// Репозиторий для работы с шаблонами (Template Bundles).
/// </summary>
public interface ITemplateBundleRepository
{
    /// <summary>
    /// Получает шаблон по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор шаблона.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Шаблон или null, если не найден.</returns>
    Task<TemplateBundle?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает шаблон по идентификатору с версиями.
    /// </summary>
    /// <param name="id">Идентификатор шаблона.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Шаблон с версиями или null, если не найден.</returns>
    Task<TemplateBundle?> GetByIdWithVersionsAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает шаблоны с пагинацией.
    /// </summary>
    /// <param name="tenantId">ID арендатора (опционально).</param>
    /// <param name="skip">Количество элементов для пропуска.</param>
    /// <param name="take">Количество элементов для взятия.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список шаблонов.</returns>
    Task<IReadOnlyList<TemplateBundle>> GetPagedAsync(Guid? tenantId = null, int skip = 0, int take = 50, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает общее количество шаблонов.
    /// </summary>
    /// <param name="tenantId">ID арендатора (опционально).</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Общее количество шаблонов.</returns>
    Task<int> GetCountAsync(Guid? tenantId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Добавляет шаблон.
    /// </summary>
    /// <param name="templateBundle">Шаблон для добавления.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    Task AddAsync(TemplateBundle templateBundle, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновляет шаблон.
    /// </summary>
    /// <param name="templateBundle">Шаблон для обновления.</param>
    void Update(TemplateBundle templateBundle);

    /// <summary>
    /// Удаляет шаблон.
    /// </summary>
    /// <param name="templateBundle">Шаблон для удаления.</param>
    void Remove(TemplateBundle templateBundle);
}
