using Ardalis.Result;
using Microsoft.Extensions.Logging;
using Moq;
using Template.Application.Features.Templates.Queries.GetTemplate;
using Template.Domain.Entities;
using Template.Domain.Interfaces;
using WorkTrack.ServiceFoundation.Time;

namespace Template.UnitTests.Application.Features.Templates.Queries.GetTemplate;

/// <summary>
/// Unit тесты для GetTemplateQueryHandler.
/// </summary>
public sealed class GetTemplateQueryHandlerTests
{
    private readonly Mock<ITemplateBundleRepository> _templateRepositoryMock;
    private readonly Mock<ILogger<GetTemplateQueryHandler>> _loggerMock;
    private readonly GetTemplateQueryHandler _handler;

    public GetTemplateQueryHandlerTests()
    {
        _templateRepositoryMock = new Mock<ITemplateBundleRepository>();
        _loggerMock = new Mock<ILogger<GetTemplateQueryHandler>>();

        _handler = new GetTemplateQueryHandler(
            _templateRepositoryMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_WhenTemplateNotFound_ShouldReturnNotFound()
    {
        // Arrange
        var templateId = Guid.NewGuid();
        var query = new GetTemplateQuery(templateId);

        _templateRepositoryMock.Setup(x => x.GetByIdAsync(templateId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TemplateBundle?)null);

        // Act
        Result<TemplateDto?> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeFalse();
        result.Status.Should().Be(ResultStatus.NotFound);
    }

    [Fact]
    public async Task Handle_WhenTemplateFound_ShouldReturnTemplateDto()
    {
        // Arrange
        var templateId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        TemplateBundle template = CreateTemplateBundle(templateId, tenantId);
        var query = new GetTemplateQuery(templateId);

        _templateRepositoryMock.Setup(x => x.GetByIdAsync(templateId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(template);

        // Act
        Result<TemplateDto?> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Id.Should().Be(templateId);
        result.Value.TenantId.Should().Be(tenantId);
    }

    private static TemplateBundle CreateTemplateBundle(Guid id, Guid tenantId)
    {
        var dateTimeProvider = new Mock<IDateTimeProvider>();
        dateTimeProvider.Setup(x => x.UtcNow).Returns(DateTime.UtcNow);

        return new TemplateBundle(
            id,
            tenantId,
            Template.Domain.Enums.TemplateType.Workspace,
            Template.Domain.ValueObjects.TemplateName.FromString("Test Template"),
            "Description",
            null,
            null,
            dateTimeProvider.Object);
    }
}
