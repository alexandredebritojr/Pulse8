using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Finance.DTOs;

namespace Pulse8.Application.Finance.Queries.GetBudgetById
{
    public class GetBudgetByIdQueryHandler : IRequestHandler<GetBudgetByIdQuery, BudgetDto>
    {
        private readonly IApplicationDbContext _context;

        public GetBudgetByIdQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<BudgetDto> Handle(GetBudgetByIdQuery request, CancellationToken cancellationToken)
        {
            // Validate GUID
            if (!Guid.TryParse(request.Id, out var budgetId))
            {
                throw new ArgumentException("Invalid Budget Id format", nameof(request.Id));
            }

            var budget = await _context.Budgets
                .FirstOrDefaultAsync(b => b.Id == budgetId, cancellationToken);

            if (budget == null)
            {
                throw new ArgumentException("Budget not found", nameof(request.Id));
            }

            return new BudgetDto
            {
                Id = budget.Id.ToString(),
                Name = budget.Name,
                Description = budget.Description,
                Amount = budget.Amount,
                Spent = budget.Spent,
                StartDate = budget.StartDate.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                EndDate = budget.EndDate.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                Status = budget.Status.ToString()
            };
        }
    }
}

