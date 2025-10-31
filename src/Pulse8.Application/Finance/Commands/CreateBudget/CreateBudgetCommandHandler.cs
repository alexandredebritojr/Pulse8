using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Finance.Commands.CreateBudget
{
    public class CreateBudgetCommandHandler : IRequestHandler<CreateBudgetCommand, CreateBudgetResponse>
    {
        private readonly IApplicationDbContext _context;

        public CreateBudgetCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<CreateBudgetResponse> Handle(CreateBudgetCommand request, CancellationToken cancellationToken)
        {
            // Validate GUID
            if (!Guid.TryParse(request.OrganizationId, out var organizationId))
            {
                throw new ArgumentException("Invalid OrganizationId format", nameof(request.OrganizationId));
            }

            var budget = new Budget
            {
                Name = request.Name,
                Description = request.Description,
                Amount = request.Amount,
                Spent = 0, // Initially zero
                StartDate = DateTime.SpecifyKind(request.StartDate, DateTimeKind.Utc),
                EndDate = DateTime.SpecifyKind(request.EndDate, DateTimeKind.Utc),
                Status = BudgetStatus.Active,
                OrganizationId = organizationId
            };

            _context.Budgets.Add(budget);
            await _context.SaveChangesAsync(cancellationToken);

            return new CreateBudgetResponse
            {
                Id = budget.Id.ToString(),
                Message = "Item de orçamento criado com sucesso"
            };
        }
    }
}
