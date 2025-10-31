using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;

namespace Pulse8.Application.Finance.Commands.DeleteBudget
{
    public class DeleteBudgetCommandHandler : IRequestHandler<DeleteBudgetCommand, DeleteBudgetResponse>
    {
        private readonly IApplicationDbContext _context;

        public DeleteBudgetCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DeleteBudgetResponse> Handle(DeleteBudgetCommand request, CancellationToken cancellationToken)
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

            // Hard delete - Remove o budget fisicamente do banco
            _context.Budgets.Remove(budget);
            await _context.SaveChangesAsync(cancellationToken);

            return new DeleteBudgetResponse
            {
                Id = budget.Id.ToString(),
                Message = "Budget deleted successfully"
            };
        }
    }
}

