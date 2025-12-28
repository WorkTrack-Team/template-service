using Template.Domain.Entities;
using Template.Domain.Enums;
using Template.Domain.Interfaces;
using Template.Domain.ValueObjects;

namespace Template.Infrastructure.Persistence.Repositories;

/// <summary>
/// Репозиторий для работы с версиями шаблонов.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class TemplateVersionRepository(ApplicationDbContext dbContext): ITemplateVersionRepository
{
    private readonly ApplicationDbContext _dbContext = Guard.Against.Null(dbContext);

    /// <inheritdoc />
    public async Task<TemplateVersion?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.TemplateVersions
            .FirstOrDefaultAsync(tv => tv.Id == id, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<TemplateVersion?> GetByVersionNumberAsync(
        Guid templateBundleId,
        VersionNumber versionNumber,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.TemplateVersions
            .FirstOrDefaultAsync(
                tv => tv.TemplateBundleId == templateBundleId && tv.VersionNumber == versionNumber,
                cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TemplateVersion>> GetByTemplateBundleIdAsync(
        Guid templateBundleId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.TemplateVersions
            .Where(tv => tv.TemplateBundleId == templateBundleId)
            .OrderBy(tv => tv.VersionNumber)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TemplateVersion>> GetByStatusAsync(
        TemplateStatus status,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.TemplateVersions
            .Where(tv => tv.Status == status)
            .OrderBy(tv => tv.CreatedAt)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task AddAsync(TemplateVersion version, CancellationToken cancellationToken = default)
    {
        Guard.Against.Null(version);
        await _dbContext.TemplateVersions.AddAsync(version, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public void Update(TemplateVersion version)
    {
        Guard.Against.Null(version);
        _dbContext.TemplateVersions.Update(version);
    }
}
