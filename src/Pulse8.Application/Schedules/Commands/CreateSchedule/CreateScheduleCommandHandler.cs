using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Schedules.Commands.CreateSchedule;

public class CreateScheduleCommandHandler : IRequestHandler<CreateScheduleCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateScheduleCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(CreateScheduleCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        // Verificar se o evento existe e pertence à organização
        var @event = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == request.EventId && 
                                    e.OrganizationId == _currentUserService.OrganizationId.Value, 
                                cancellationToken);

        if (@event == null)
        {
            return Result<Guid>.Failure("Event not found.");
        }

        // Verificar se há conflito de horário
        var conflictingSchedule = await _context.Schedules
            .Include(s => s.Event)
            .Where(s => s.Event.OrganizationId == _currentUserService.OrganizationId.Value &&
                       ((request.StartTime >= s.StartTime && request.StartTime < s.EndTime) ||
                        (request.EndTime > s.StartTime && request.EndTime <= s.EndTime) ||
                        (request.StartTime <= s.StartTime && request.EndTime >= s.EndTime)))
            .FirstOrDefaultAsync(cancellationToken);

        if (conflictingSchedule != null)
        {
            return Result<Guid>.Failure("There is a schedule conflict with an existing schedule.");
        }

        var schedule = new Schedule
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Location = request.Location,
            EventId = request.EventId
        };

        _context.Schedules.Add(schedule);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(schedule.Id);
    }
}
