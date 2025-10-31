using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Promoters.Commands.DeletePromoter;

public record DeletePromoterCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; init; }
}

