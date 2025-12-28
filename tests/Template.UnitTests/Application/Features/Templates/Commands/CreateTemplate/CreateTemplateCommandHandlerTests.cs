using System.Text.Json;

using Ardalis.Result;
using Microsoft.Extensions.Logging;
using Moq;
using Template.Application.Features.Templates.Commands.CreateTemplate;
using Template.Domain.Entities;
using Template.Domain.Interfaces;
using Template.Domain.Services;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Events;
using WorkTrack.ServiceFoundation.Time;

namespace Template.UnitTests.Application.Features.Templates.Commands.CreateTemplate;

/// <summary>
/// Unit тесты для CreateTemplateCommandHandler.
/// </summary>
public sealed class CreateTemplateCommandHandlerTests
{
    private readonly Mock<ITemplateBundleRepository> _templateRepositoryMock;
    private readonly Mock<ITemplateVersionRepository> _versionRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;
    private readonly Mock<IIntegrationEventPublisher> _eventPublisherMock;
    private readonly Mock<ITemplateFactory> _templateFactoryMock;
    private readonly Mock<IValueObjectFactory> _valueObjectFactoryMock;
    private readonly Mock<ILogger<CreateTemplateCommandHandler>> _loggerMock;
    private readonly CreateTemplateCommandHandler _handler;

    public CreateTemplateCommandHandlerTests()
    {
        _templateRepositoryMock = new Mock<ITemplateBundleRepository>();
        _versionRepositoryMock = new Mock<ITemplateVersionRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _dateTimeProviderMock = new Mock<IDateTimeProvider>();
        _eventPublisherMock = new Mock<IIntegrationEventPublisher>();
        _templateFactoryMock = new Mock<ITemplateFactory>();
        _valueObjectFactoryMock = new Mock<IValueObjectFactory>();
        _loggerMock = new Mock<ILogger<CreateTemplateCommandHandler>>();

        _dateTimeProviderMock.Setup(x => x.UtcNow).Returns(DateTime.UtcNow);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        _eventPublisherMock.Setup(x => x.PublishAsync(It.IsAny<IIntegrationEvent>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _handler = new CreateTemplateCommandHandler(
            _templateRepositoryMock.Object,
            _versionRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _dateTimeProviderMock.Object,
            _eventPublisherMock.Object,
            _templateFactoryMock.Object,
            _valueObjectFactoryMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldCreateTemplate()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var content = JsonDocument.Parse("""{"workspace": {"name": "Test"}}""");
        var command = new CreateTemplateCommand(
            tenantId,
            "Workspace",
            "Test Template",
            "Description",
            content);

        _templateFactoryMock.Setup(x => x.Create(
            It.IsAny<Guid>(),
            tenantId,
            It.IsAny<Template.Domain.Enums.TemplateType>(),
            It.IsAny<Template.Domain.ValueObjects.TemplateName>(),
            "Description",
            It.IsAny<JsonDocument?>(),
            It.IsAny<JsonDocument?>(),
            _dateTimeProviderMock.Object))
            .Returns<Guid, Guid, Template.Domain.Enums.TemplateType, Template.Domain.ValueObjects.TemplateName, string, JsonDocument?, JsonDocument?, IDateTimeProvider>((id, _, _, _, _, _, _, _) => CreateTemplateBundle(id, tenantId));

        _valueObjectFactoryMock.Setup(x => x.CreateTemplateType("Workspace"))
            .Returns(Template.Domain.Enums.TemplateType.Workspace);
        _valueObjectFactoryMock.Setup(x => x.CreateTemplateName("Test Template"))
            .Returns(Template.Domain.ValueObjects.TemplateName.FromString("Test Template"));
        _valueObjectFactoryMock.Setup(x => x.CreateFirstVersion())
            .Returns(Template.Domain.ValueObjects.VersionNumber.First());
        _valueObjectFactoryMock.Setup(x => x.CreateContentHash(content))
            .Returns(Template.Domain.ValueObjects.ContentHash.FromContent(content));
        _valueObjectFactoryMock.Setup(x => x.CreateJsonDocument(It.IsAny<Dictionary<string, object>?>()))
            .Returns((JsonDocument?)null);

        // Act
        Result<CreateTemplateResponse> result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TemplateId.Should().NotBeEmpty();
        result.Value.TenantId.Should().Be(tenantId);

        _templateRepositoryMock.Verify(x => x.AddAsync(It.IsAny<TemplateBundle>(), It.IsAny<CancellationToken>()), Times.Once);
        _versionRepositoryMock.Verify(x => x.AddAsync(It.IsAny<TemplateVersion>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _eventPublisherMock.Verify(x => x.PublishAsync(It.IsAny<IIntegrationEvent>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenInvalidType_ShouldReturnInvalidResult()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var content = JsonDocument.Parse("""{"workspace": {"name": "Test"}}""");
        var command = new CreateTemplateCommand(
            tenantId,
            "InvalidType",
            "Test Template",
            null,
            content);

        _valueObjectFactoryMock.Setup(x => x.CreateTemplateType("InvalidType"))
            .Throws(new ArgumentException("Неизвестный тип шаблона"));

        // Act
        Result<CreateTemplateResponse> result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeFalse();
        result.Status.Should().Be(ResultStatus.Invalid);
    }

    private TemplateBundle CreateTemplateBundle(Guid id, Guid tenantId)
    {
        return new TemplateBundle(
            id,
            tenantId,
            Template.Domain.Enums.TemplateType.Workspace,
            Template.Domain.ValueObjects.TemplateName.FromString("Test Template"),
            "Description",
            null,
            null,
            _dateTimeProviderMock.Object);
    }
}
