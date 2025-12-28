namespace Template.Application.Installers;

using Mappings;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Template.Domain.Services;
using WorkTrack.ServiceFoundation.Installers;

/// <summary>
/// Установщик сервисов для Application слоя.
/// </summary>
public sealed class ApplicationServiceInstaller : ServiceInstallerBase
{
    /// <summary>
    /// Устанавливает сервисы Application слоя.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    protected override void InstallServicesInternal(IServiceCollection services, IConfiguration configuration)
    {
        // Handlers и Validators регистрируются автоматически через MediatR и FluentValidation
        // в AddWorkTrackFoundation, если указать сборку Application в CommandHandlerAssemblies

        // Регистрация Mapster
        var typeAdapterConfig = new TypeAdapterConfig();
        MappingConfig.ConfigureMappings(typeAdapterConfig);
        services.AddSingleton(typeAdapterConfig);
        services.AddScoped<IMapper>(sp => new Mapper(typeAdapterConfig));

        // Регистрация Domain Services (фабрики)
        services.AddScoped<ITemplateFactory, TemplateFactory>();
        services.AddScoped<IValueObjectFactory, ValueObjectFactory>();
    }
}
