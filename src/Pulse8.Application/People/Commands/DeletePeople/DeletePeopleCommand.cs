using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.People.Commands.DeletePeople;

public record DeletePeopleCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; init; }
}
