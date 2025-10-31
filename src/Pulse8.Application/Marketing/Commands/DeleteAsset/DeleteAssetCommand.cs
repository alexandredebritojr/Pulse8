using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Marketing.Commands.DeleteAsset;

public record DeleteAssetCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; init; }
}

