using System.Text.Json;
using Template.Domain.Entities;
using Template.Domain.Enums;
using Template.Domain.ValueObjects;
using WorkTrack.ServiceFoundation.Time;

namespace Template.Domain.Services;

/// <summary>
/// Реализация фабрики для создания TemplateBundle.
/// </summary>
public sealed class TemplateFactory : ITemplateFactory
{
    /// <inheritdoc />
    public TemplateBundle Create(
        Guid id,
        Guid tenantId,
        TemplateType type,
        TemplateName name,
        string? description = null,
        JsonDocument? metadata = null,
        JsonDocument? settings = null,
        IDateTimeProvider? dateTimeProvider = null)
    {
        return new TemplateBundle(
            id,
            tenantId,
            type,
            name,
            description,
            metadata,
            settings,
            dateTimeProvider);
    }
}
