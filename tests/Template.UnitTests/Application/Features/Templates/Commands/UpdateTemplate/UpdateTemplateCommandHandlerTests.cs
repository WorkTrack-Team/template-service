using Ardalis.Result;
using Microsoft.Extensions.Logging;
using Moq;
using Template.Application.Features.Templates.Commands.UpdateTemplate;
using Template.Domain.Entities;
using Template.Domain.Interfaces;
using Template.Domain.ValueObjects;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Events;
using WorkTrack.ServiceFoundation.Time;

namespace Template.UnitTests.Application.Features.Templates.Commands.UpdateTemplate;

/// <summary>
/// Unit тесты для UpdateTemplateCommandHandler.
/// </summary>
public sealed class UpdateTemplateCommandHandlerTests
{
    private readonly Mock<ITemplateBundleRepository> _templateRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;
    private readonly Mock<IIntegrationEventPublisher> _eventPublisherMock;
    private readonly Mock<ILogger<UpdateTemplateCommandHandler>> _loggerMock;
    private readonly UpdateTemplateCommandHandler _handler;

    public UpdateTemplateCommandHandlerTests()
    {
        _templateRepositoryMock = new Mock<ITemplateBundleRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _dateTimeProviderMock = new Mock<IDateTimeProvider>();
        _eventPublisherMock = new Mock<IIntegrationEventPublisher>();
        _loggerMock = new Mock<ILogger<UpdateTemplateCommandHandler>>();

        _dateTimeProviderMock.Setup(x => x.UtcNow).Returns(DateTime.UtcNow);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        _eventPublisherMock.Setup(x => x.PublishAsync(It.IsAny<IIntegrationEvent>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _handler = new UpdateTemplateCommandHandler(
            _templateRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _dateTimeProviderMock.Object,
            _eventPublisherMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_WhenTemplateNotFound_ShouldReturnNotFound()
    {
        // Arrange
        var templateId = Guid.NewGuid();
        var command = new UpdateTemplateCommand(templateId, "New Name", null, null, null);

        _templateRepositoryMock.Setup(x => x.GetByIdAsync(templateId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TemplateBundle?)null);

        // Act
        Result<UpdateTemplateResponse> result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeFalse();
        result.Status.Should().Be(ResultStatus.NotFound);
    }

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldUpdateTemplate()
    {
        // Arrange
        var templateId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        TemplateBundle template = CreateTemplateBundle(templateId, tenantId);
        var command = new UpdateTemplateCommand(templateId, "Updated Name", "Updated Description", null, null);

        _templateRepositoryMock.Setup(x => x.GetByIdAsync(templateId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(template);

        // Act
        Result<UpdateTemplateResponse> result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeTrue();
        template.Name.Value.Should().Be("Updated Name");
        template.Description.Should().Be("Updated Description");

        _templateRepositoryMock.Verify(x => x.Update(It.IsAny<TemplateBundle>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _eventPublisherMock.Verify(x => x.PublishAsync(It.IsAny<IIntegrationEvent>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    private TemplateBundle CreateTemplateBundle(Guid id, Guid tenantId)
    {
        return new TemplateBundle(
            id,
            tenantId,
            Template.Domain.Enums.TemplateType.Workspace,
            TemplateName.FromString("Original Name"),
            "Original Description",
            null,
            null,
            _dateTimeProviderMock.Object);
    }
}
