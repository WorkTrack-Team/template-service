namespace Template.Application.Mappings;

using Ardalis.GuardClauses;
using Contracts.Events;
using Domain.Entities;
using Mapster;

/// <summary>
/// Конфигурация маппинга для Mapster.
/// </summary>
/// <remarks>
/// Маппинг из Application Response в API Response и из API Request в Application Command
/// настраивается в API слое, так как Application слой не должен зависеть от API.
/// Mapster автоматически маппит идентичные свойства, поэтому явная конфигурация не требуется.
/// </remarks>
public static class MappingConfig
{
    /// <summary>
    /// Настраивает маппинг для всех сущностей и DTOs.
    /// </summary>
    /// <param name="config">Конфигурация TypeAdapterConfig.</param>
    public static void ConfigureMappings(TypeAdapterConfig config)
    {
        Guard.Against.Null(config);
        ConfigureIntegrationEventMappings(config);
        // Маппинги из Domain Entities в Application DTOs настраиваются здесь
        // Маппинги из Application в API настраиваются в API слое
    }

    private static void ConfigureIntegrationEventMappings(TypeAdapterConfig config)
    {
        // TemplateBundle -> TemplateCreatedIntegrationEvent
        config.NewConfig<TemplateBundle, TemplateCreatedIntegrationEvent>()
            .Map(dest => dest.TemplateId, src => src.Id)
            .Map(dest => dest.TenantId, src => src.TenantId)
            .Map(dest => dest.Type, src => src.Type.Name)
            .Map(dest => dest.Name, src => src.Name.Value)
            .Map(dest => dest.Version, src => src.LatestVersion.Value)
            .Map(dest => dest.CreatedAt, src => src.CreatedAt);

        // TemplateBundle -> TemplateUpdatedIntegrationEvent
        config.NewConfig<TemplateBundle, TemplateUpdatedIntegrationEvent>()
            .Map(dest => dest.TemplateId, src => src.Id)
            .Map(dest => dest.TenantId, src => src.TenantId)
            .Map(dest => dest.Type, src => src.Type.Name)
            .Map(dest => dest.Name, src => src.Name.Value)
            .Map(dest => dest.UpdatedAt, src => src.UpdatedAt ?? src.CreatedAt);

        // TemplateBundle -> TemplateDeletedIntegrationEvent
        config.NewConfig<TemplateBundle, TemplateDeletedIntegrationEvent>()
            .Map(dest => dest.TemplateId, src => src.Id)
            .Map(dest => dest.TenantId, src => src.TenantId)
            .Map(dest => dest.Type, src => src.Type.Name)
            .Map(dest => dest.Name, src => src.Name.Value)
            .Map(dest => dest.DeletedAt, src => src.DeletedAt ?? DateTime.UtcNow);
    }
}
