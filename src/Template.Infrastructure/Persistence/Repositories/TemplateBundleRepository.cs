using Template.Domain.Entities;
using Template.Domain.Interfaces;

namespace Template.Infrastructure.Persistence.Repositories;

/// <summary>
/// Репозиторий для работы с шаблонами (Template Bundles).
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class TemplateBundleRepository(ApplicationDbContext dbContext): ITemplateBundleRepository
{
    private readonly ApplicationDbContext _dbContext = Guard.Against.Null(dbContext);

    /// <inheritdoc />
    public async Task<TemplateBundle?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.TemplateBundles
            .FirstOrDefaultAsync(tb => tb.Id == id && !tb.IsDeleted, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<TemplateBundle?> GetByIdWithVersionsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.TemplateBundles
            .Include(tb => tb.Versions)
            .FirstOrDefaultAsync(tb => tb.Id == id && !tb.IsDeleted, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TemplateBundle>> GetPagedAsync(
        Guid? tenantId = null,
        int skip = 0,
        int take = 50,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TemplateBundle> query = _dbContext.TemplateBundles
            .Where(tb => !tb.IsDeleted)
            .AsQueryable();

        if (tenantId.HasValue)
        {
            query = query.Where(tb => tb.TenantId == tenantId.Value);
        }

        return await query
            .OrderBy(tb => tb.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<int> GetCountAsync(Guid? tenantId = null, CancellationToken cancellationToken = default)
    {
        IQueryable<TemplateBundle> query = _dbContext.TemplateBundles
            .Where(tb => !tb.IsDeleted)
            .AsQueryable();

        if (tenantId.HasValue)
        {
            query = query.Where(tb => tb.TenantId == tenantId.Value);
        }

        return await query.CountAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task AddAsync(TemplateBundle templateBundle, CancellationToken cancellationToken = default)
    {
        Guard.Against.Null(templateBundle);
        await _dbContext.TemplateBundles.AddAsync(templateBundle, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public void Update(TemplateBundle templateBundle)
    {
        Guard.Against.Null(templateBundle);
        _dbContext.TemplateBundles.Update(templateBundle);
    }

    /// <inheritdoc />
    public void Remove(TemplateBundle templateBundle)
    {
        Guard.Against.Null(templateBundle);
        _dbContext.TemplateBundles.Remove(templateBundle);
    }
}
