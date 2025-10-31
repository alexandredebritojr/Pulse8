using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Finance.DTOs;

namespace Pulse8.Application.Finance.Queries.GetAllExpenses;

public class GetAllExpensesQueryHandler : IRequestHandler<GetAllExpensesQuery, Result<GetAllExpensesResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetAllExpensesQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<GetAllExpensesResponse>> Handle(GetAllExpensesQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<GetAllExpensesResponse>.Failure("User not authenticated or organization not found.");
        }

        // Buscar despesas da organização do usuário
        var query = _context.Expenses
            .Include(e => e.Event)
            .Include(e => e.Supplier)
            .Include(e => e.Organization)
            .Where(e => e.OrganizationId == _currentUserService.OrganizationId);

        // Apply filters
        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            query = query.Where(e => e.Title.Contains(request.SearchTerm) || 
                                   e.Description.Contains(request.SearchTerm) ||
                                   e.InvoiceNumber!.Contains(request.SearchTerm));
        }

        if (request.Status.HasValue)
        {
            query = query.Where(e => e.Status == request.Status.Value);
        }

        if (request.Type.HasValue)
        {
            query = query.Where(e => e.Type == request.Type.Value);
        }

        if (request.SupplierId.HasValue)
        {
            query = query.Where(e => e.SupplierId == request.SupplierId.Value);
        }

        if (request.EventId.HasValue)
        {
            query = query.Where(e => e.EventId == request.EventId.Value);
        }

        if (request.StartDate.HasValue)
        {
            query = query.Where(e => e.DueDate >= request.StartDate.Value);
        }

        if (request.EndDate.HasValue)
        {
            query = query.Where(e => e.DueDate <= request.EndDate.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Calculate totals
        var totalAmount = await query.SumAsync(e => e.Amount, cancellationToken);
        var paidAmount = await query.Where(e => e.Status == Domain.Entities.ExpenseStatus.Paid).SumAsync(e => e.Amount, cancellationToken);
        var pendingAmount = totalAmount - paidAmount;

        // Apply sorting
        query = request.SortBy?.ToLower() switch
        {
            "title" => request.SortDescending ? query.OrderByDescending(e => e.Title) : query.OrderBy(e => e.Title),
            "amount" => request.SortDescending ? query.OrderByDescending(e => e.Amount) : query.OrderBy(e => e.Amount),
            "duedate" => request.SortDescending ? query.OrderByDescending(e => e.DueDate) : query.OrderBy(e => e.DueDate),
            "status" => request.SortDescending ? query.OrderByDescending(e => e.Status) : query.OrderBy(e => e.Status),
            _ => request.SortDescending ? query.OrderByDescending(e => e.DueDate) : query.OrderBy(e => e.DueDate)
        };

        // Apply pagination
        var expenses = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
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
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        var response = new GetAllExpensesResponse
        {
            Expenses = expenses,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalPages = totalPages,
            TotalAmount = totalAmount,
            PaidAmount = paidAmount,
            PendingAmount = pendingAmount
        };

        return Result<GetAllExpensesResponse>.Success(response);
    }
}
