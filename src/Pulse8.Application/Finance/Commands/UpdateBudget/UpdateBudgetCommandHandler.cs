using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Finance.Commands.UpdateBudget
{
    public class UpdateBudgetCommandHandler : IRequestHandler<UpdateBudgetCommand, UpdateBudgetResponse>
    {
        private readonly IApplicationDbContext _context;

        public UpdateBudgetCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UpdateBudgetResponse> Handle(UpdateBudgetCommand request, CancellationToken cancellationToken)
        {
            // Validate GUIDs
            if (!Guid.TryParse(request.Id, out var budgetId))
            {
                throw new ArgumentException("Invalid Budget Id format", nameof(request.Id));
            }

            if (!Guid.TryParse(request.OrganizationId, out var organizationId))
            {
                throw new ArgumentException("Invalid OrganizationId format", nameof(request.OrganizationId));
            }

            var budget = await _context.Budgets
                .FirstOrDefaultAsync(b => b.Id == budgetId, cancellationToken);

            if (budget == null)
            {
                throw new ArgumentException("Budget not found", nameof(request.Id));
            }

            // Update budget properties
            budget.Name = request.Name;
            budget.Description = request.Description;
            budget.Amount = request.Amount;
            budget.StartDate = DateTime.SpecifyKind(request.StartDate, DateTimeKind.Utc);
            budget.EndDate = DateTime.SpecifyKind(request.EndDate, DateTimeKind.Utc);
            budget.OrganizationId = organizationId;

            await _context.SaveChangesAsync(cancellationToken);

            return new UpdateBudgetResponse
            {
                Id = budget.Id.ToString(),
                Message = "Budget updated successfully"
            };
        }
    }
}

