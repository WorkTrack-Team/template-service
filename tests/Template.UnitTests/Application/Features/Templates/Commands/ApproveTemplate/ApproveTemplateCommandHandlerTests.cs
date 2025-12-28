using Ardalis.Result;
using Microsoft.Extensions.Logging;
using Moq;
using Template.Application.Features.Templates.Commands.ApproveTemplate;
using Template.Domain.Entities;
using Template.Domain.Interfaces;
using Template.Domain.ValueObjects;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.ServiceFoundation.Time;

namespace Template.UnitTests.Application.Features.Templates.Commands.ApproveTemplate;

/// <summary>
/// Unit тесты для ApproveTemplateCommandHandler.
/// </summary>
public sealed class ApproveTemplateCommandHandlerTests
{
    private readonly Mock<ITemplateBundleRepository> _templateRepositoryMock;
    private readonly Mock<ITemplateVersionRepository> _versionRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;
    private readonly Mock<ILogger<ApproveTemplateCommandHandler>> _loggerMock;
    private readonly ApproveTemplateCommandHandler _handler;

    public ApproveTemplateCommandHandlerTests()
    {
        _templateRepositoryMock = new Mock<ITemplateBundleRepository>();
        _versionRepositoryMock = new Mock<ITemplateVersionRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _dateTimeProviderMock = new Mock<IDateTimeProvider>();
        _loggerMock = new Mock<ILogger<ApproveTemplateCommandHandler>>();

        _dateTimeProviderMock.Setup(x => x.UtcNow).Returns(DateTime.UtcNow);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new ApproveTemplateCommandHandler(
            _templateRepositoryMock.Object,
            _versionRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _dateTimeProviderMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_WhenTemplateNotFound_ShouldReturnNotFound()
    {
        // Arrange
        var templateId = Guid.NewGuid();
        var command = new ApproveTemplateCommand(templateId, 1, Guid.NewGuid(), null, null);

        _templateRepositoryMock.Setup(x => x.GetByIdAsync(templateId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TemplateBundle?)null);

        // Act
        Result<ApproveTemplateResponse> result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeFalse();
        result.Status.Should().Be(ResultStatus.NotFound);
    }

    [Fact]
    public async Task Handle_WhenVersionNotFound_ShouldReturnNotFound()
    {
        // Arrange
        var templateId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        TemplateBundle template = CreateTemplateBundle(templateId, tenantId);
        var command = new ApproveTemplateCommand(templateId, 1, Guid.NewGuid(), null, null);

        _templateRepositoryMock.Setup(x => x.GetByIdAsync(templateId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(template);
        _versionRepositoryMock.Setup(x => x.GetByVersionNumberAsync(templateId, It.IsAny<VersionNumber>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TemplateVersion?)null);

        // Act
        Result<ApproveTemplateResponse> result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeFalse();
        result.Status.Should().Be(ResultStatus.NotFound);
    }

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldApproveVersion()
    {
        // Arrange
        var templateId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var versionId = Guid.NewGuid();
        var reviewerId = Guid.NewGuid();
        TemplateBundle template = CreateTemplateBundle(templateId, tenantId);
        TemplateVersion version = CreateVersion(versionId, templateId);
        version.SubmitForReview(Guid.NewGuid(), null, _dateTimeProviderMock.Object);

        var command = new ApproveTemplateCommand(templateId, 1, reviewerId, "Great!", 5);

        _templateRepositoryMock.Setup(x => x.GetByIdAsync(templateId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(template);
        _versionRepositoryMock.Setup(x => x.GetByVersionNumberAsync(templateId, It.IsAny<VersionNumber>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(version);

        // Act
        Result<ApproveTemplateResponse> result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeTrue();
        version.Status.Name.Should().Be("Approved");
        version.ReviewedBy.Should().Be(reviewerId);

        _versionRepositoryMock.Verify(x => x.Update(It.IsAny<TemplateVersion>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private TemplateBundle CreateTemplateBundle(Guid id, Guid tenantId)
    {
        return new TemplateBundle(
            id,
            tenantId,
            Template.Domain.Enums.TemplateType.Workspace,
            TemplateName.FromString("Test Template"),
            null,
            null,
            null,
            _dateTimeProviderMock.Object);
    }

    private TemplateVersion CreateVersion(Guid id, Guid templateBundleId)
    {
        return new TemplateVersion(
            id,
            templateBundleId,
            VersionNumber.First(),
            System.Text.Json.JsonDocument.Parse("""{"test": "value"}"""),
            ContentHash.FromJsonString("""{"test": "value"}"""),
            _dateTimeProviderMock.Object);
    }
}
