using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Finance.DTOs;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Finance.Queries.GetExpenseById;

public class GetExpenseByIdQueryHandler : IRequestHandler<GetExpenseByIdQuery, Result<ExpenseDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetExpenseByIdQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ExpenseDto>> Handle(GetExpenseByIdQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<ExpenseDto>.Failure("User not authenticated or organization not found.");
        }

        var expense = await _context.Expenses
            .Include(e => e.Event)
            .Include(e => e.Supplier)
            .Include(e => e.Organization)
            .Where(e => e.Id == request.Id && 
                       e.OrganizationId == _currentUserService.OrganizationId)
            .Select(e => new ExpenseDto
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                Amount = e.Amount,
                DueDate = e.DueDate,
                PaidDate = e.PaidDate,
                Status = e.Status,
                Type = e.Type,
                InvoiceNumber = e.InvoiceNumber,
                Notes = e.Notes,
                EventId = e.EventId,
                EventName = e.Event.Name,
                SupplierId = e.SupplierId,
                SupplierName = e.Supplier != null ? e.Supplier.Name : null,
                OrganizationId = e.OrganizationId,
                OrganizationName = e.Organization.Name
            })
            .FirstOrDefaultAsync(cancellationToken);

        return Result<ExpenseDto>.Success(expense);
    }
}
