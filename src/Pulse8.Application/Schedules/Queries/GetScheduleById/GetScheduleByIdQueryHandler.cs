using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Schedules.Queries.GetSchedules;

namespace Pulse8.Application.Schedules.Queries.GetScheduleById;

public class GetScheduleByIdQueryHandler : IRequestHandler<GetScheduleByIdQuery, Result<ScheduleDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetScheduleByIdQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ScheduleDto>> Handle(GetScheduleByIdQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<ScheduleDto>.Failure("User not authenticated or organization not found.");
        }

        var schedule = await _context.Schedules
            .Include(s => s.Event)
            .Where(s => s.Id == request.Id && 
                       s.Event.OrganizationId == _currentUserService.OrganizationId.Value)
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
            .FirstOrDefaultAsync(cancellationToken);

        if (schedule == null)
        {
            return Result<ScheduleDto>.Failure("Schedule not found.");
        }

        return Result<ScheduleDto>.Success(schedule);
    }
}
