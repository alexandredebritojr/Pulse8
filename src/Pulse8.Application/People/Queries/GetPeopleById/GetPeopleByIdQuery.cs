using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.People.Queries.GetPeople;

namespace Pulse8.Application.People.Queries.GetPeopleById;

public record GetPeopleByIdQuery : IRequest<Result<PeopleDto>>
{
    public Guid Id { get; init; }
}
