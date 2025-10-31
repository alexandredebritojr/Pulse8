using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Auth.Models;

namespace Pulse8.Application.Auth.Queries;

public class GetMeQuery : IRequest<Result<UserResponse>>
{
    public Guid UserId { get; set; }
}
