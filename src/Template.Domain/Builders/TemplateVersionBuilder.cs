using System.Text.Json;
using Template.Domain.Entities;
using Template.Domain.ValueObjects;
using WorkTrack.ServiceFoundation.Time;

namespace Template.Domain.Builders;

/// <summary>
/// Builder для создания TemplateVersion (Builder Pattern).
/// </summary>
public sealed class TemplateVersionBuilder
{
    private Guid _id = Guid.NewGuid();
    private Guid _templateBundleId;
    private VersionNumber? _versionNumber;
    private JsonDocument? _content;
    private ContentHash? _contentHash;
    private IDateTimeProvider? _dateTimeProvider;

    /// <summary>
    /// Устанавливает ID версии.
    /// </summary>
    /// <param name="id">Уникальный идентификатор версии.</param>
    /// <returns>Экземпляр билдера для цепочки вызовов.</returns>
    public TemplateVersionBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    /// <summary>
    /// Устанавливает ID шаблона.
    /// </summary>
    /// <param name="templateBundleId">ID шаблона (Template Bundle).</param>
    /// <returns>Экземпляр билдера для цепочки вызовов.</returns>
    public TemplateVersionBuilder WithTemplateBundleId(Guid templateBundleId)
    {
        _templateBundleId = templateBundleId;
        return this;
    }

    /// <summary>
    /// Устанавливает номер версии.
    /// </summary>
    /// <param name="versionNumber">Номер версии.</param>
    /// <returns>Экземпляр билдера для цепочки вызовов.</returns>
    public TemplateVersionBuilder WithVersionNumber(VersionNumber versionNumber)
    {
        _versionNumber = versionNumber;
        return this;
    }

    /// <summary>
    /// Устанавливает номер версии из числа.
    /// </summary>
    /// <param name="versionNumber">Номер версии в виде числа.</param>
    /// <returns>Экземпляр билдера для цепочки вызовов.</returns>
    public TemplateVersionBuilder WithVersionNumber(int versionNumber)
    {
        _versionNumber = VersionNumber.FromInt(versionNumber);
        return this;
    }

    /// <summary>
    /// Устанавливает первую версию.
    /// </summary>
    /// <returns>Экземпляр билдера для цепочки вызовов.</returns>
    public TemplateVersionBuilder WithFirstVersion()
    {
        _versionNumber = VersionNumber.First();
        return this;
    }

    /// <summary>
    /// Устанавливает контент шаблона.
    /// </summary>
    /// <param name="content">JSON контент шаблона.</param>
    /// <returns>Экземпляр билдера для цепочки вызовов.</returns>
    public TemplateVersionBuilder WithContent(JsonDocument content)
    {
        _content = content;
        _contentHash = ContentHash.FromContent(content);
        return this;
    }

    /// <summary>
    /// Устанавливает провайдер времени.
    /// </summary>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    /// <returns>Экземпляр билдера для цепочки вызовов.</returns>
    public TemplateVersionBuilder WithDateTimeProvider(IDateTimeProvider? dateTimeProvider)
    {
        _dateTimeProvider = dateTimeProvider;
        return this;
    }

    /// <summary>
    /// Создает TemplateVersion.
    /// </summary>
    /// <returns>Экземпляр TemplateVersion.</returns>
    /// <exception cref="InvalidOperationException">Если не указаны обязательные параметры.</exception>
    public TemplateVersion Build()
    {
        if (_templateBundleId == Guid.Empty)
        {
            throw new InvalidOperationException("TemplateBundleId is required");
        }

        if (_versionNumber == null)
        {
            throw new InvalidOperationException("VersionNumber is required");
        }

        if (_content == null)
        {
            throw new InvalidOperationException("Content is required");
        }

        if (_contentHash == null)
        {
            _contentHash = ContentHash.FromContent(_content);
        }

        return new TemplateVersion(
            _id,
            _templateBundleId,
            _versionNumber,
            _content,
            _contentHash,
            _dateTimeProvider);
    }
}
