namespace Template.Api.Services;

using Ardalis.GuardClauses;

using Grpc.Core;

using MediatR;

using Microsoft.Extensions.Logging;

using Template.Application.Features.Templates.Queries.GetTemplate;
using Template.Contracts.Protos;

/// <summary>
/// gRPC сервис для работы с шаблонами.
/// </summary>
internal sealed class TemplateGrpcService(
    ISender sender,
    ILogger<TemplateGrpcService> logger)
    : TemplateRegistry.TemplateRegistryBase
{
    private readonly ISender _sender = Guard.Against.Null(sender);
    private readonly ILogger<TemplateGrpcService> _logger = Guard.Against.Null(logger);

    /// <inheritdoc />
    public override async Task<GetTemplateResponse> GetTemplate(
        GetTemplateRequest request,
        ServerCallContext context)
    {
        Guard.Against.Null(request);
        Guard.Against.Null(context);

        if (!Guid.TryParse(request.TemplateId, out Guid templateId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid template_id format"));
        }

        try
        {
            var query = new GetTemplateQuery(templateId);
            var result = await _sender.Send(query, context.CancellationToken).ConfigureAwait(false);

            if (!result.IsSuccess || result.Value is null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, "Template not found"));
            }

            var template = result.Value;
            var response = new GetTemplateResponse
            {
                TemplateId = template.Id.ToString(),
                TenantId = template.TenantId.ToString(),
                Type = template.Type,
                Name = template.Name,
                Description = template.Description ?? string.Empty,
                LatestVersion = template.LatestVersion,
                PublishedVersion = template.PublishedVersion ?? 0,
                UsageCount = template.UsageCount,
                Status = template.PublishedVersion.HasValue ? "Published" : "Draft",
                CreatedAt = ((DateTimeOffset)template.CreatedAt).ToUnixTimeSeconds(),
                UpdatedAt = template.UpdatedAt.HasValue ? ((DateTimeOffset)template.UpdatedAt.Value).ToUnixTimeSeconds() : 0,
            };

            return response;
        }
        catch (RpcException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in gRPC GetTemplate");
            throw new RpcException(new Status(StatusCode.Internal, "Internal server error"));
        }
    }

    /// <inheritdoc />
    public override async Task<GetTemplateResponse> GetPublishedTemplate(
        GetPublishedTemplateRequest request,
        ServerCallContext context)
    {
        Guard.Against.Null(request);
        Guard.Against.Null(context);

        if (!Guid.TryParse(request.TemplateId, out Guid templateId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid template_id format"));
        }

        try
        {
            var query = new GetTemplateQuery(templateId);
            var result = await _sender.Send(query, context.CancellationToken).ConfigureAwait(false);

            if (!result.IsSuccess || result.Value is null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, "Template not found"));
            }

            var template = result.Value;

            if (!template.PublishedVersion.HasValue)
            {
                throw new RpcException(new Status(StatusCode.NotFound, "Template has no published version"));
            }

            var response = new GetTemplateResponse
            {
                TemplateId = template.Id.ToString(),
                TenantId = template.TenantId.ToString(),
                Type = template.Type,
                Name = template.Name,
                Description = template.Description ?? string.Empty,
                LatestVersion = template.LatestVersion,
                PublishedVersion = template.PublishedVersion.Value,
                UsageCount = template.UsageCount,
                Status = "Published",
                CreatedAt = ((DateTimeOffset)template.CreatedAt).ToUnixTimeSeconds(),
                UpdatedAt = template.UpdatedAt.HasValue ? ((DateTimeOffset)template.UpdatedAt.Value).ToUnixTimeSeconds() : 0,
            };

            return response;
        }
        catch (RpcException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in gRPC GetPublishedTemplate");
            throw new RpcException(new Status(StatusCode.Internal, "Internal server error"));
        }
    }

    /// <inheritdoc />
    public override async Task<ListTemplatesResponse> ListTemplates(
        ListTemplatesRequest request,
        ServerCallContext context)
    {
        Guard.Against.Null(request);
        Guard.Against.Null(context);

        try
        {
            Guid? tenantId = null;
            if (!string.IsNullOrWhiteSpace(request.TenantId))
            {
                if (!Guid.TryParse(request.TenantId, out Guid parsedTenantId))
                {
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid tenant_id format"));
                }

                tenantId = parsedTenantId;
            }

            var query = new Template.Application.Features.Templates.Queries.ListTemplates.ListTemplatesQuery(
                tenantId,
                request.Skip,
                request.Take);

            var result = await _sender.Send(query, context.CancellationToken).ConfigureAwait(false);

            if (!result.IsSuccess)
            {
                throw new RpcException(new Status(StatusCode.Internal, "Failed to retrieve templates"));
            }

            var response = new ListTemplatesResponse
            {
                TotalCount = result.Value.TotalCount,
                Skip = result.Value.Skip,
                Take = result.Value.Take,
            };

            foreach (var template in result.Value.Templates)
            {
                response.Templates.Add(new GetTemplateResponse
                {
                    TemplateId = template.Id.ToString(),
                    TenantId = template.TenantId.ToString(),
                    Type = template.Type,
                    Name = template.Name,
                    Description = template.Description ?? string.Empty,
                    LatestVersion = template.LatestVersion,
                    PublishedVersion = template.PublishedVersion ?? 0,
                    UsageCount = template.UsageCount,
                    Status = template.PublishedVersion.HasValue ? "Published" : "Draft",
                    CreatedAt = ((DateTimeOffset)template.CreatedAt).ToUnixTimeSeconds(),
                    UpdatedAt = template.UpdatedAt.HasValue ? ((DateTimeOffset)template.UpdatedAt.Value).ToUnixTimeSeconds() : 0,
                });
            }

            return response;
        }
        catch (RpcException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in gRPC ListTemplates");
            throw new RpcException(new Status(StatusCode.Internal, "Internal server error"));
        }
    }

    /// <inheritdoc />
    public override async Task<TemplateExistsResponse> TemplateExists(
        TemplateExistsRequest request,
        ServerCallContext context)
    {
        Guard.Against.Null(request);
        Guard.Against.Null(context);

        if (!Guid.TryParse(request.TemplateId, out Guid templateId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid template_id format"));
        }

        try
        {
            var query = new GetTemplateQuery(templateId);
            var result = await _sender.Send(query, context.CancellationToken).ConfigureAwait(false);

            return new TemplateExistsResponse
            {
                Exists = result.IsSuccess && result.Value is not null,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in gRPC TemplateExists");
            throw new RpcException(new Status(StatusCode.Internal, "Internal server error"));
        }
    }

    /// <inheritdoc />
    public override Task<GetTemplateContentResponse> GetTemplateContent(
        GetTemplateContentRequest request,
        ServerCallContext context)
    {
        Guard.Against.Null(request);
        Guard.Against.Null(context);

        // GetTemplateContent будет реализован в следующей итерации
        // когда будет добавлен репозиторий для получения версий шаблонов
        throw new RpcException(new Status(StatusCode.Unimplemented, "GetTemplateContent not yet implemented"));
    }
}
