using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Schedules.Queries.GetSchedules;

public class GetSchedulesQueryHandler : IRequestHandler<GetSchedulesQuery, Result<GetSchedulesResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetSchedulesQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<GetSchedulesResponse>> Handle(GetSchedulesQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<GetSchedulesResponse>.Failure("User not authenticated or organization not found.");
        }

        var query = _context.Schedules
            .Include(s => s.Event)
            .Where(s => s.Event.OrganizationId == _currentUserService.OrganizationId.Value);

        // Apply filters
        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLower();
            query = query.Where(s => 
                EF.Functions.Like(s.Title.ToLower(), $"%{searchTerm}%") ||
                EF.Functions.Like(s.Description.ToLower(), $"%{searchTerm}%") ||
                EF.Functions.Like(s.Location.ToLower(), $"%{searchTerm}%"));
        }

        if (request.EventId.HasValue)
        {
            query = query.Where(s => s.EventId == request.EventId.Value);
        }

        if (request.StartDate.HasValue)
        {
            query = query.Where(s => s.StartTime >= request.StartDate.Value);
        }

        if (request.EndDate.HasValue)
        {
            query = query.Where(s => s.EndTime <= request.EndDate.Value);
        }

        if (!string.IsNullOrEmpty(request.Location))
        {
            query = query.Where(s => s.Location!.Contains(request.Location));
        }

        // Apply sorting
        query = request.SortBy?.ToLower() switch
        {
            "title" => request.SortDescending ? query.OrderByDescending(s => s.Title) : query.OrderBy(s => s.Title),
            "starttime" => request.SortDescending ? query.OrderByDescending(s => s.StartTime) : query.OrderBy(s => s.StartTime),
            "endtime" => request.SortDescending ? query.OrderByDescending(s => s.EndTime) : query.OrderBy(s => s.EndTime),
            "location" => request.SortDescending ? query.OrderByDescending(s => s.Location) : query.OrderBy(s => s.Location),
            _ => request.SortDescending ? query.OrderByDescending(s => s.StartTime) : query.OrderBy(s => s.StartTime)
        };

        var totalCount = await query.CountAsync(cancellationToken);

        var schedules = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(s => new ScheduleDto
            {
                Id = s.Id,
                Title = s.Title,
                Description = s.Description,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                Location = s.Location,
                EventId = s.EventId,
                EventName = s.Event.Name
            })
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        var response = new GetSchedulesResponse
        {
            Schedules = schedules,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalPages = totalPages
        };

        return Result<GetSchedulesResponse>.Success(response);
    }
}
