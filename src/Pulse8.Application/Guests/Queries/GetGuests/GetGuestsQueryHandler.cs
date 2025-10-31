using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Guests.Queries.GetGuests;

public class GetGuestsQueryHandler : IRequestHandler<GetGuestsQuery, Result<GetGuestsResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetGuestsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<GetGuestsResponse>> Handle(GetGuestsQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<GetGuestsResponse>.Failure("User not authenticated or organization not found.");
        }

        var query = _context.Guests
            .Include(g => g.Event)
            .Where(eg => eg.EventId == request.EventId);

        // Apply filters
        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            query = query.Where(eg => eg.Name.Contains(request.SearchTerm) || 
                                   eg.Email.Contains(request.SearchTerm) ||
                                   eg.Document.Contains(request.SearchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Calculate status counts
        var checkedInCount = await query.CountAsync(eg => eg.CheckInDate.HasValue, cancellationToken);
        var pendingCount = await query.CountAsync(eg => !eg.CheckInDate.HasValue, cancellationToken);

        // Apply sorting
        query = request.SortBy?.ToLower() switch
        {
            "name" => request.SortDescending ? query.OrderByDescending(eg => eg.Name) : query.OrderBy(eg => eg.Name),
            "email" => request.SortDescending ? query.OrderByDescending(eg => eg.Email) : query.OrderBy(eg => eg.Email),
            "checkindate" => request.SortDescending ? query.OrderByDescending(eg => eg.CheckInDate) : query.OrderBy(eg => eg.CheckInDate),
            _ => request.SortDescending ? query.OrderByDescending(eg => eg.Name) : query.OrderBy(eg => eg.Name)
        };

        // Apply pagination
        var guests = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(eg => new GuestDto
            {
                Id = eg.Id,
                Name = eg.Name,
                Email = eg.Email,
                Phone = eg.Phone,
                Document = eg.Document,
                CheckInDate = eg.CheckInDate,
                EventId = eg.EventId,
                EventName = eg.Event.Name
            })
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        var response = new GetGuestsResponse
        {
            Guests = guests,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalPages = totalPages,
            CheckedInCount = checkedInCount,
            PendingCount = pendingCount
        };

        return Result<GetGuestsResponse>.Success(response);
    }
}

