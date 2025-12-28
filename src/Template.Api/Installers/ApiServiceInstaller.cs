namespace Template.Api.Installers;

using Ardalis.GuardClauses;

using FastEndpoints;

using Mapster;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Template.Api.Mappings;

using WorkTrack.ServiceFoundation.Installers;

/// <summary>
/// Установщик сервисов для API слоя.
/// </summary>
internal sealed class ApiServiceInstaller : ServiceInstallerBase
{
    /// <summary>
    /// Устанавливает сервисы API слоя.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    protected override void InstallServicesInternal(IServiceCollection services, IConfiguration configuration)
    {
        Guard.Against.Null(configuration);

        // Регистрация FastEndpoints вместо контроллеров
        services.AddFastEndpoints();

        // CORS только для Development окружения
        string environment = configuration["ASPNETCORE_ENVIRONMENT"] ?? "Production";
        if (environment == "Development")
        {
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.AllowAnyOrigin();
                    policy.AllowAnyMethod();
                    policy.AllowAnyHeader();
                });
            });
        }

        // Настройка Mapster для API слоя (маппинги API <-> Application)
        ServiceProvider serviceProvider = services.BuildServiceProvider();
        TypeAdapterConfig? typeAdapterConfig = serviceProvider.GetService<TypeAdapterConfig>();
        if (typeAdapterConfig is not null)
        {
            ApiMappingConfig.ConfigureMappings(typeAdapterConfig);
        }
        else
        {
            // Если TypeAdapterConfig еще не зарегистрирован, создаем новый
            typeAdapterConfig = new TypeAdapterConfig();
            ApiMappingConfig.ConfigureMappings(typeAdapterConfig);
            services.AddSingleton(typeAdapterConfig);
        }
    }
}
