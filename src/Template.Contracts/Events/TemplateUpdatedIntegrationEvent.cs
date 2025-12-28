using WorkTrack.Events;

namespace Template.Contracts.Events;

/// <summary>
/// Интеграционное событие обновления шаблона.
/// </summary>
public sealed record TemplateUpdatedIntegrationEvent(
    Guid TemplateId,
    Guid TenantId,
    string Type,
    string Name,
    DateTime UpdatedAt): BaseIntegrationEvent;
