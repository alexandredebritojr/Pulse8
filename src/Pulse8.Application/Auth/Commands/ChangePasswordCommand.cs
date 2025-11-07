using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Auth.Commands;

public class ChangePasswordCommand : IRequest<Result<ChangePasswordResponse>>
{
    public Guid UserId { get; set; }
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

public class ChangePasswordResponse
{
    public string Message { get; set; } = string.Empty;
}



