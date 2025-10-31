using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Schedules.Commands.UpdateSchedule;

public class UpdateScheduleCommandHandler : IRequestHandler<UpdateScheduleCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateScheduleCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(UpdateScheduleCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        var schedule = await _context.Schedules
            .Include(s => s.Event)
            .FirstOrDefaultAsync(s => s.Id == request.Id && 
                                    s.Event.OrganizationId == _currentUserService.OrganizationId.Value, 
                                cancellationToken);

        if (schedule == null)
        {
            return Result<Guid>.Failure("Schedule not found.");
        }

        // Verificar se há conflito de horário (excluindo o próprio schedule)
        var conflictingSchedule = await _context.Schedules
            .Include(s => s.Event)
            .Where(s => s.Id != request.Id &&
                       s.Event.OrganizationId == _currentUserService.OrganizationId.Value &&
                       ((request.StartTime >= s.StartTime && request.StartTime < s.EndTime) ||
                        (request.EndTime > s.StartTime && request.EndTime <= s.EndTime) ||
                        (request.StartTime <= s.StartTime && request.EndTime >= s.EndTime)))
            .FirstOrDefaultAsync(cancellationToken);

        if (conflictingSchedule != null)
        {
            return Result<Guid>.Failure("There is a schedule conflict with an existing schedule.");
        }

        schedule.Title = request.Title;
        schedule.Description = request.Description;
        schedule.StartTime = request.StartTime;
        schedule.EndTime = request.EndTime;
        schedule.Location = request.Location;

        _context.Schedules.Update(schedule);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(schedule.Id);
    }
}
