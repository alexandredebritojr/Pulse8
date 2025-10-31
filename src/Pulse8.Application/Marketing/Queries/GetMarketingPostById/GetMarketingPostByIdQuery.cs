using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Marketing.Queries.GetMarketingPosts;

namespace Pulse8.Application.Marketing.Queries.GetMarketingPostById;

public record GetMarketingPostByIdQuery : IRequest<Result<MarketingPostDto>>
{
    public Guid Id { get; init; }
}
