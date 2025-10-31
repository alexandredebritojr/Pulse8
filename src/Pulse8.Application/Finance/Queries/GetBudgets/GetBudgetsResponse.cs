using Pulse8.Application.Finance.DTOs;

namespace Pulse8.Application.Finance.Queries.GetBudgets
{
    public class GetBudgetsResponse
    {
        public List<BudgetDto> Budgets { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}



