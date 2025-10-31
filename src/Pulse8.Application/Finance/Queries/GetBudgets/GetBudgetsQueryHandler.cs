using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Finance.DTOs;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Finance.Queries.GetBudgets
{
    public class GetBudgetsQueryHandler : IRequestHandler<GetBudgetsQuery, GetBudgetsResponse>
    {
        private readonly IApplicationDbContext _context;

        public GetBudgetsQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<GetBudgetsResponse> Handle(GetBudgetsQuery request, CancellationToken cancellationToken)
        {
            // Validate OrganizationId
            if (!Guid.TryParse(request.OrganizationId, out var organizationId))
            {
                throw new ArgumentException("Invalid OrganizationId format", nameof(request.OrganizationId));
            }

            var query = _context.Budgets
                .Where(b => b.OrganizationId == organizationId);

            // Apply search filter
            if (!string.IsNullOrEmpty(request.SearchTerm))
            {
                query = query.Where(b => 
                    b.Name.Contains(request.SearchTerm) ||
                    b.Description!.Contains(request.SearchTerm));
            }

            // Apply status filter
            if (!string.IsNullOrEmpty(request.StatusFilter) && request.StatusFilter != "all")
            {
                if (Enum.TryParse<BudgetStatus>(request.StatusFilter, out var status))
                {
                    query = query.Where(b => b.Status == status);
                }
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var budgetEntities = await query
                .OrderByDescending(b => b.Name)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            var budgets = budgetEntities.Select(b => new BudgetDto
            {
                Id = b.Id.ToString(),
                Name = b.Name,
                Description = b.Description,
                Amount = b.Amount,
                Spent = b.Spent,
                StartDate = b.StartDate.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                EndDate = b.EndDate.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                Status = b.Status.ToString()
            }).ToList();

            return new GetBudgetsResponse
            {
                Budgets = budgets,
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize)
            };
        }
    }
}
