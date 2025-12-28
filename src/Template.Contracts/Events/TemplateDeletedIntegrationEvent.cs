using WorkTrack.Events;

namespace Template.Contracts.Events;

/// <summary>
/// Интеграционное событие удаления шаблона.
/// </summary>
public sealed record TemplateDeletedIntegrationEvent(
    Guid TemplateId,
    Guid TenantId,
    string Type,
    string Name,
    DateTime DeletedAt): BaseIntegrationEvent;
