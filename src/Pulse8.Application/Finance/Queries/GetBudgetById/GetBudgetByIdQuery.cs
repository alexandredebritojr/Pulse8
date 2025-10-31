using MediatR;
using Pulse8.Application.Finance.DTOs;

namespace Pulse8.Application.Finance.Queries.GetBudgetById
{
    public class GetBudgetByIdQuery : IRequest<BudgetDto>
    {
        public string Id { get; set; } = string.Empty;
    }
}



