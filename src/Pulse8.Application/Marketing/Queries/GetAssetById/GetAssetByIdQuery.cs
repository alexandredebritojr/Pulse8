using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Marketing.Queries.GetAssetById;

public record GetAssetByIdQuery : IRequest<Result<GetAssetByIdResponse>>
{
    public Guid Id { get; init; }
}

public record GetAssetByIdResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string FilePath { get; init; } = string.Empty;
    public long FileSize { get; init; }
    public string Type { get; init; } = string.Empty;
    public string MimeType { get; init; } = string.Empty;
    public Guid OrganizationId { get; init; }
    public string OrganizationName { get; init; } = string.Empty;
    public Guid EventId { get; init; }
    public string EventName { get; init; } = string.Empty;
}
