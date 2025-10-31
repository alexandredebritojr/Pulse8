using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Events.Commands.UpdateEvent;

public class UpdateEventCommandHandler : IRequestHandler<UpdateEventCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateEventCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(UpdateEventCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        var @event = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == request.Id && 
                                    e.OrganizationId == _currentUserService.OrganizationId.Value, cancellationToken);

        if (@event == null)
        {
            return Result<Guid>.Failure("Event not found.");
        }

        @event.Name = request.Name;
        @event.Description = request.Description;
        @event.Location = request.Location;
        @event.Address = request.Address;
        @event.City = request.City;
        @event.State = request.State;
        @event.Capacity = request.Capacity;
        @event.StartDate = DateTime.SpecifyKind(request.StartDate, DateTimeKind.Utc);
        @event.EndDate = DateTime.SpecifyKind(request.EndDate, DateTimeKind.Utc);
        @event.Status = GetEventStatus(request.Status);
        @event.TicketPrice = request.TicketPrice;
        @event.ImageUrl = request.ImageUrl;
        @event.BannerUrl = request.BannerUrl;
        @event.Website = request.Website;
        @event.SocialMedia = request.SocialMedia;
        @event.TotalBudget = request.TotalBudget;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(@event.Id);
    }

    private EventStatus GetEventStatus(string? status)
    {
        if (string.IsNullOrEmpty(status)) return EventStatus.Draft;
        
        return status.ToLower() switch
        {
            "draft" => EventStatus.Draft,
            "planning" => EventStatus.Planning,
            "active" => EventStatus.Active,
            "completed" => EventStatus.Completed,
            "cancelled" => EventStatus.Cancelled,
            _ => EventStatus.Draft
        };
    }
}

