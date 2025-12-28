using WorkTrack.Events;

namespace Template.Contracts.Events;

/// <summary>
/// Интеграционное событие создания шаблона.
/// </summary>
public sealed record TemplateCreatedIntegrationEvent(
    Guid TemplateId,
    Guid TenantId,
    string Type,
    string Name,
    int Version,
    DateTime CreatedAt): BaseIntegrationEvent;
