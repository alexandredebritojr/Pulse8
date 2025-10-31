using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Marketing.Commands.DeleteMarketingPost;

public record DeleteMarketingPostCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; init; }
}
