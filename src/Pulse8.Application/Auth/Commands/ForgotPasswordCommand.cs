using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Auth.Commands;

public class ForgotPasswordCommand : IRequest<Result<ForgotPasswordResponse>>
{
    public string Email { get; set; } = string.Empty;
}

public class ForgotPasswordResponse
{
    public string Message { get; set; } = string.Empty;
}



