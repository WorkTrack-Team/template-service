using Ardalis.Result;
using Microsoft.Extensions.Logging;
using Moq;
using Template.Application.Features.Templates.Queries.ListTemplates;
using Template.Domain.Entities;
using Template.Domain.Interfaces;
using WorkTrack.ServiceFoundation.Time;

namespace Template.UnitTests.Application.Features.Templates.Queries.ListTemplates;

/// <summary>
/// Unit тесты для ListTemplatesQueryHandler.
/// </summary>
public sealed class ListTemplatesQueryHandlerTests
{
    private readonly Mock<ITemplateBundleRepository> _templateRepositoryMock;
    private readonly Mock<ILogger<ListTemplatesQueryHandler>> _loggerMock;
    private readonly ListTemplatesQueryHandler _handler;

    public ListTemplatesQueryHandlerTests()
    {
        _templateRepositoryMock = new Mock<ITemplateBundleRepository>();
        _loggerMock = new Mock<ILogger<ListTemplatesQueryHandler>>();

        _handler = new ListTemplatesQueryHandler(
            _templateRepositoryMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_WhenTemplatesExist_ShouldReturnList()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var templates = new List<TemplateBundle>
        {
            CreateTemplateBundle(Guid.NewGuid(), tenantId),
            CreateTemplateBundle(Guid.NewGuid(), tenantId),
        };
        var query = new ListTemplatesQuery(tenantId, 0, 10);

        _templateRepositoryMock.Setup(x => x.GetPagedAsync(tenantId, 0, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(templates);

        _templateRepositoryMock.Setup(x => x.GetCountAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);

        // Act
        Result<ListTemplatesResponse> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Templates.Should().HaveCount(2);
    }

    [Fact]
    public async Task Handle_WhenNoTemplates_ShouldReturnEmptyList()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var query = new ListTemplatesQuery(tenantId, 0, 10);

        _templateRepositoryMock.Setup(x => x.GetPagedAsync(tenantId, 0, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<TemplateBundle>());

        _templateRepositoryMock.Setup(x => x.GetCountAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        // Act
        Result<ListTemplatesResponse> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Templates.Should().BeEmpty();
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
