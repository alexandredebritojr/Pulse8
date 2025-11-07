using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Users.Queries.GetUsers;

namespace Pulse8.Application.Users.Queries.GetUserById;

public class GetUserByIdQuery : IRequest<Result<UserDto>>
{
    public Guid Id { get; set; }
}





