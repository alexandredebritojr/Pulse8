using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Finance.Commands.DeleteExpense;

public record DeleteExpenseCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; init; }
}

