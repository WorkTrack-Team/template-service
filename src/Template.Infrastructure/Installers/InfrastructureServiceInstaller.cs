using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Template.Domain.Interfaces;
using Template.Infrastructure.Persistence;
using Template.Infrastructure.Persistence.Repositories;
using WorkTrack.Data.DependencyInjection;
using WorkTrack.ServiceFoundation.Installers;

namespace Template.Infrastructure.Installers;

/// <summary>
/// Установщик сервисов для Infrastructure слоя.
/// </summary>
public sealed class InfrastructureServiceInstaller : ServiceInstallerBase
{
    /// <summary>
    /// Устанавливает сервисы Infrastructure слоя.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    protected override void InstallServicesInternal(IServiceCollection services, IConfiguration configuration)
    {
        // Регистрация WorkTrack.Data с ApplicationDbContext
        services.AddWorkTrackData<ApplicationDbContext>(
            configuration,
            options =>
            {
                // Переопределяем KeyPrefix из Template, если не указан в конфиге
                if (string.IsNullOrWhiteSpace(options.CachedRepositoryOptions.KeyPrefix))
                {
                    string? serviceName = configuration["WorkTrack:Template"];
                    options.CachedRepositoryOptions.KeyPrefix = serviceName ?? "Template";
                }
            },
            dbContextOptions =>
            {
                // Дополнительная настройка DbContext из конфигурации
                if (configuration.GetValue("WorkTrack:Data:EnableSensitiveDataLogging", false))
                {
                    dbContextOptions.EnableSensitiveDataLogging();
                }

                if (configuration.GetValue("WorkTrack:Data:EnableDetailedErrors", false))
                {
                    dbContextOptions.EnableDetailedErrors();
                }
            });

        // Регистрация репозиториев
        services.AddScoped<ITemplateBundleRepository, TemplateBundleRepository>();
        services.AddScoped<ITemplateVersionRepository, TemplateVersionRepository>();

        // Регистрация Health Checks
        const string databaseTag = "ready";
        services.AddHealthChecks()
            .AddCheck<HealthChecks.DatabaseHealthCheck>("database", tags: [databaseTag]);
    }
}
