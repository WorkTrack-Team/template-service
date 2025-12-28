namespace Template.Application.IntegrationEventHandlers;

using Ardalis.GuardClauses;
using DotNetCore.CAP;
using Identity.Contracts.Events;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Template.Application.Features.Templates.Commands.CreateTemplate;
using WorkTrack.Events;
using WorkTrack.Events.Attributes;

/// <summary>
/// Обработчик интеграционного события создания арендатора.
/// Автоматически создает preset шаблоны для нового арендатора.
/// </summary>
[IntegrationEventHandler("identity.tenant.created.v1", "Автоматическое создание preset шаблонов для нового арендатора")]
[System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix", Justification = "Integration event handler naming convention")]
public sealed class TenantCreatedIntegrationEventHandler(
    ISender sender,
    IConfiguration configuration,
    ILogger<TenantCreatedIntegrationEventHandler> logger)
    : IIntegrationEventHandler<TenantCreatedIntegrationEvent>, ICapSubscribe
{
    private readonly ISender _sender = Guard.Against.Null(sender);
    private readonly ILogger<TenantCreatedIntegrationEventHandler> _logger = Guard.Against.Null(logger);

    /// <summary>
    /// Обрабатывает событие создания арендатора.
    /// </summary>
    /// <param name="event">Событие создания арендатора.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    [CapSubscribe("identity.tenant.created.v1")]
    public async Task HandleAsync(TenantCreatedIntegrationEvent @event, CancellationToken cancellationToken = default)
    {
        Guard.Against.Null(@event);

        try
        {
            _logger.LogInformation(
                "Received tenant created event: TenantId={TenantId}, Name={Name}, Slug={Slug}",
                @event.TenantId,
                @event.Name,
                @event.Slug);

            // Создаем preset шаблон для нового арендатора
            // Загружаем preset шаблон из конфигурации или используем дефолтный
            System.Text.Json.JsonDocument presetContent;

            string? presetTemplateJson = configuration["Template:DefaultPresetTemplate"];
            if (!string.IsNullOrWhiteSpace(presetTemplateJson))
            {
                try
                {
                    presetContent = System.Text.Json.JsonDocument.Parse(presetTemplateJson);
                    _logger.LogDebug("Using preset template from configuration");
                }
                catch (System.Text.Json.JsonException ex)
                {
                    _logger.LogWarning(
                        ex,
                        "Failed to parse preset template from configuration. Using default template.");
                    presetContent = GetDefaultPresetTemplate();
                }
            }
            else
            {
                presetContent = GetDefaultPresetTemplate();
                _logger.LogDebug("Using default preset template");
            }

            var createCommand = new CreateTemplateCommand(
                @event.TenantId,
                "TenantPreset",
                "Default Workspace Template",
                "Default workspace template for new tenant",
                presetContent,
                new Dictionary<string, object>
                {
                    { "preset", true },
                    { "auto_created", true },
                    { "tenant_slug", @event.Slug },
                });

            Result<CreateTemplateResponse> result = await _sender.Send(createCommand, cancellationToken).ConfigureAwait(false);

            if (result.IsSuccess)
            {
                _logger.LogInformation(
                    "Preset template created for tenant: TenantId={TenantId}, TemplateId={TemplateId}",
                    @event.TenantId,
                    result.Value.TemplateId);
            }
            else
            {
                _logger.LogWarning(
                    "Failed to create preset template for tenant: TenantId={TenantId}, Errors={Errors}",
                    @event.TenantId,
                    string.Join(", ", result.Errors));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to create preset template for tenant: TenantId={TenantId}",
                @event.TenantId);
            // Пробрасываем исключение для повторной попытки CAP
            throw new InvalidOperationException(
                $"Failed to create preset template for tenant {@event.TenantId}: {ex.Message}",
                ex);
        }
    }

    /// <summary>
    /// Возвращает дефолтный preset шаблон.
    /// </summary>
    /// <returns>JsonDocument с дефолтным шаблоном.</returns>
    private static System.Text.Json.JsonDocument GetDefaultPresetTemplate()
    {
        return System.Text.Json.JsonDocument.Parse("""
            {
                "workspace": {
                    "name": "Default Workspace",
                    "boards": [],
                    "automations": []
                }
            }
            """);
    }
}
