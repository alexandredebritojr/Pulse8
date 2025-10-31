using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Guests.Queries.GetAllGuests;

public class GetAllGuestsQueryHandler : IRequestHandler<GetAllGuestsQuery, Result<GetAllGuestsResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetAllGuestsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<GetAllGuestsResponse>> Handle(GetAllGuestsQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<GetAllGuestsResponse>.Failure("User not authenticated or organization not found.");
        }

        var query = _context.Guests
            .Include(eg => eg.Event)
            .Where(eg => eg.Event.OrganizationId == _currentUserService.OrganizationId);

        // Apply filters
        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            query = query.Where(eg => eg.Name.Contains(request.SearchTerm) || 
                                   eg.Email.Contains(request.SearchTerm) ||
                                   eg.Document.Contains(request.SearchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Apply sorting
        query = request.SortBy?.ToLower() switch
        {
            "name" => request.SortDescending ? query.OrderByDescending(eg => eg.Name) : query.OrderBy(eg => eg.Name),
            "email" => request.SortDescending ? query.OrderByDescending(eg => eg.Email) : query.OrderBy(eg => eg.Email),
            _ => query.OrderBy(eg => eg.Name)
        };

        // Apply pagination
        var guests = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(eg => new GetGuests.GuestDto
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

        // Get statistics
        var allGuestsQuery = _context.Guests
            .Include(eg => eg.Event)
            .Where(eg => eg.Event.OrganizationId == _currentUserService.OrganizationId);

        var checkedInCount = await allGuestsQuery.CountAsync(eg => eg.CheckInDate.HasValue, cancellationToken);
        var pendingCount = await allGuestsQuery.CountAsync(eg => !eg.CheckInDate.HasValue, cancellationToken);

        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        return Result<GetAllGuestsResponse>.Success(new GetAllGuestsResponse
        {
            Guests = guests,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalPages = totalPages,
            CheckedInCount = checkedInCount,
            PendingCount = pendingCount
        });
    }
}
