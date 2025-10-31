using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Finance.DTOs;

namespace Pulse8.Application.Finance.Queries.GetExpenseById;

public record GetExpenseByIdQuery : IRequest<Result<ExpenseDto>>
{
    public Guid Id { get; init; }
}

