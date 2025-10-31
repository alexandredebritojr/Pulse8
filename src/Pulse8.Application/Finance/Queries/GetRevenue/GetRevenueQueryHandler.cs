using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Finance.Queries.GetRevenue;

public class GetRevenueQueryHandler : IRequestHandler<GetRevenueQuery, Result<GetRevenueResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetRevenueQueryHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<GetRevenueResponse>> Handle(GetRevenueQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var query = _context.Revenues
                .Include(r => r.Event)
                .Include(r => r.Organization)
                .Where(r => r.OrganizationId == _currentUserService.OrganizationId!.Value);

            // Apply filters
            if (!string.IsNullOrEmpty(request.SearchTerm))
            {
                var searchTerm = request.SearchTerm.ToLower();
                query = query.Where(r => 
                    EF.Functions.Like(r.Source.ToLower(), $"%{searchTerm}%") ||
                    EF.Functions.Like(r.Reference.ToLower(), $"%{searchTerm}%") ||
                    EF.Functions.Like(r.Notes.ToLower(), $"%{searchTerm}%"));
            }

            if (request.EventId.HasValue)
            {
                query = query.Where(r => r.EventId == request.EventId.Value);
            }

            if (request.DateFrom.HasValue)
            {
                query = query.Where(r => r.Date >= request.DateFrom.Value);
            }

            if (request.DateTo.HasValue)
            {
                query = query.Where(r => r.Date <= request.DateTo.Value);
            }

            // Apply sorting
            query = request.SortBy?.ToLower() switch
            {
                "amount" => request.SortDescending ? query.OrderByDescending(r => r.Amount) : query.OrderBy(r => r.Amount),
                "source" => request.SortDescending ? query.OrderByDescending(r => r.Source) : query.OrderBy(r => r.Source),
                "date" => request.SortDescending ? query.OrderByDescending(r => r.Date) : query.OrderBy(r => r.Date),
                _ => request.SortDescending ? query.OrderByDescending(r => r.Date) : query.OrderBy(r => r.Date)
            };

            var totalCount = await query.CountAsync(cancellationToken);
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);
            var totalAmount = await query.SumAsync(r => r.Amount, cancellationToken);

            var revenues = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(r => new RevenueDto
                {
                    Id = r.Id,
                    Source = r.Source,
                    Amount = r.Amount,
                    Date = r.Date,
                    Reference = r.Reference,
                    Notes = r.Notes,
                    EventId = r.EventId,
                    EventName = r.Event.Name,
                    OrganizationId = r.OrganizationId,
                    OrganizationName = r.Organization.Name
                })
                .ToListAsync(cancellationToken);

            var response = new GetRevenueResponse
            {
                Revenues = revenues,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                TotalPages = totalPages,
                TotalAmount = totalAmount
            };

            return Result<GetRevenueResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<GetRevenueResponse>.Failure($"Erro ao buscar receitas: {ex.Message}");
        }
    }
}
