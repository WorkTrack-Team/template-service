using WorkTrack.Events;

namespace Template.Contracts.Events;

/// <summary>
/// Интеграционное событие публикации шаблона.
/// </summary>
public sealed record TemplatePublishedIntegrationEvent(
    Guid TemplateId,
    Guid TenantId,
    string Type,
    string Name,
    int Version,
    DateTime PublishedAt): BaseIntegrationEvent;
