using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Suppliers.Queries.GetSuppliers;

public class GetSuppliersQueryHandler : IRequestHandler<GetSuppliersQuery, Result<GetSuppliersResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetSuppliersQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<GetSuppliersResponse>> Handle(GetSuppliersQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<GetSuppliersResponse>.Failure("User not authenticated or organization not found.");
        }

        var query = _context.Suppliers
            .Include(s => s.Organization)
            .Where(s => s.OrganizationId == _currentUserService.OrganizationId.Value);

        // Apply filters
        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            var searchTermLower = request.SearchTerm.ToLower();
            query = query.Where(s => EF.Functions.Like(s.Name.ToLower(), $"%{searchTermLower}%") || 
                                   EF.Functions.Like(s.Document.ToLower(), $"%{searchTermLower}%") ||
                                   EF.Functions.Like(s.Email.ToLower(), $"%{searchTermLower}%"));
        }

        if (request.Status.HasValue)
        {
            query = query.Where(s => s.Status == request.Status.Value);
        }

        if (!string.IsNullOrEmpty(request.City))
        {
            query = query.Where(s => s.City!.Contains(request.City));
        }

        if (!string.IsNullOrEmpty(request.State))
        {
            query = query.Where(s => s.State!.Contains(request.State));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Apply sorting
        query = request.SortBy?.ToLower() switch
        {
            "name" => request.SortDescending ? query.OrderByDescending(s => s.Name) : query.OrderBy(s => s.Name),
            "document" => request.SortDescending ? query.OrderByDescending(s => s.Document) : query.OrderBy(s => s.Document),
            "email" => request.SortDescending ? query.OrderByDescending(s => s.Email) : query.OrderBy(s => s.Email),
            "city" => request.SortDescending ? query.OrderByDescending(s => s.City) : query.OrderBy(s => s.City),
            "status" => request.SortDescending ? query.OrderByDescending(s => s.Status) : query.OrderBy(s => s.Status),
            _ => request.SortDescending ? query.OrderByDescending(s => s.Name) : query.OrderBy(s => s.Name)
        };

        // Apply pagination
        var suppliers = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(s => new SupplierDto
            {
                Id = s.Id,
                Name = s.Name,
                Document = s.Document,
                Email = s.Email,
                Phone = s.Phone,
                Address = s.Address,
                City = s.City,
                State = s.State,
                ZipCode = s.ZipCode,
                PixKey = s.PixKey,
                BankAccount = s.BankAccount,
                Notes = s.Notes,
                Status = s.Status,
                OrganizationId = s.OrganizationId,
                OrganizationName = s.Organization.Name,
                ExpenseCount = 0,
                TotalExpenseAmount = 0
            })
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        var response = new GetSuppliersResponse
        {
            Suppliers = suppliers,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalPages = totalPages
        };

        return Result<GetSuppliersResponse>.Success(response);
    }
}
