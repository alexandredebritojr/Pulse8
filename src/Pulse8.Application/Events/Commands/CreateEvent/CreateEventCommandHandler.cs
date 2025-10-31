using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Events.Commands.CreateEvent;

public class CreateEventCommandHandler : IRequestHandler<CreateEventCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateEventCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(CreateEventCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        var @event = new Event
        {
            Name = request.Name,
            Description = request.Description,
            Location = request.Location,
            Address = request.Address,
            City = request.City,
            State = request.State,
            Capacity = request.Capacity,
            StartDate = DateTime.SpecifyKind(request.StartDate, DateTimeKind.Utc),
            EndDate = DateTime.SpecifyKind(request.EndDate, DateTimeKind.Utc),
            TicketPrice = request.TicketPrice,
            ImageUrl = request.ImageUrl,
            BannerUrl = request.BannerUrl,
            Website = request.Website,
            SocialMedia = request.SocialMedia,
            TotalBudget = request.TotalBudget,
            Status = GetEventStatus(request.Status),
            OrganizationId = _currentUserService.OrganizationId.Value
        };

        _context.Events.Add(@event);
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

