using Microsoft.EntityFrameworkCore;
using Template.Domain.Entities;
using WorkTrack.Data.Persistence;

namespace Template.Infrastructure.Persistence;

/// <summary>
/// Контекст базы данных приложения.
/// </summary>
/// <param name="options">Параметры конфигурации контекста базы данных.</param>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : WorkTrackDbContext(options)
{
    /// <summary>
    /// Получает набор данных для шаблонов (Template Bundles).
    /// </summary>
    public DbSet<TemplateBundle> TemplateBundles => Set<TemplateBundle>();

    /// <summary>
    /// Получает набор данных для версий шаблонов.
    /// </summary>
    public DbSet<TemplateVersion> TemplateVersions => Set<TemplateVersion>();

    /// <summary>
    /// Настраивает модель данных.
    /// </summary>
    /// <param name="modelBuilder">Построитель модели.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        Guard.Against.Null(modelBuilder);

        base.OnModelCreating(modelBuilder);

        // Применение конфигураций из текущей сборки
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    /// <summary>
    /// Настраивает соглашения модели.
    /// </summary>
    /// <param name="configurationBuilder">Построитель конфигурации.</param>
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);
    }
}
