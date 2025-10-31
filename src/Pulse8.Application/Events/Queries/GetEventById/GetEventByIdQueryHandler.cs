using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Events.Queries.GetEventById;

public class GetEventByIdQueryHandler : IRequestHandler<GetEventByIdQuery, Result<EventDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetEventByIdQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<EventDto>> Handle(GetEventByIdQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<EventDto>.Failure("User not authenticated or organization not found.");
        }

        var @event = await _context.Events
            .Where(e => e.Id == request.Id && 
                       e.OrganizationId == _currentUserService.OrganizationId.Value)
            .Select(e => new EventDto
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description,
                Location = e.Location,
                Address = e.Address,
                City = e.City,
                State = e.State,
                Capacity = e.Capacity,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                Status = e.Status.ToString(),
                TicketPrice = e.TicketPrice,
                ImageUrl = e.ImageUrl,
                BannerUrl = e.BannerUrl,
                Website = e.Website,
                SocialMedia = e.SocialMedia,
                TotalBudget = e.TotalBudget,
                TotalCost = e.TotalCost,
                OrganizationId = e.OrganizationId,
                OrganizationName = e.Organization.Name
            })
            .FirstOrDefaultAsync(cancellationToken);

        return Result<EventDto>.Success(@event);
    }
}

