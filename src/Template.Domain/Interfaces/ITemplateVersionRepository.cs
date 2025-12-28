using Template.Domain.Entities;
using Template.Domain.Enums;
using Template.Domain.ValueObjects;

namespace Template.Domain.Interfaces;

/// <summary>
/// Репозиторий для работы с версиями шаблонов.
/// </summary>
public interface ITemplateVersionRepository
{
    /// <summary>
    /// Получает версию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор версии.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Версия или null, если не найдена.</returns>
    Task<TemplateVersion?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает версию шаблона по номеру версии.
    /// </summary>
    /// <param name="templateBundleId">ID шаблона.</param>
    /// <param name="versionNumber">Номер версии.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Версия или null, если не найдена.</returns>
    Task<TemplateVersion?> GetByVersionNumberAsync(Guid templateBundleId, VersionNumber versionNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает все версии шаблона.
    /// </summary>
    /// <param name="templateBundleId">ID шаблона.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список версий.</returns>
    Task<IReadOnlyList<TemplateVersion>> GetByTemplateBundleIdAsync(Guid templateBundleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает версии по статусу.
    /// </summary>
    /// <param name="status">Статус версии.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список версий.</returns>
    Task<IReadOnlyList<TemplateVersion>> GetByStatusAsync(TemplateStatus status, CancellationToken cancellationToken = default);

    /// <summary>
    /// Добавляет версию.
    /// </summary>
    /// <param name="version">Версия для добавления.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    Task AddAsync(TemplateVersion version, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновляет версию.
    /// </summary>
    /// <param name="version">Версия для обновления.</param>
    void Update(TemplateVersion version);
}
