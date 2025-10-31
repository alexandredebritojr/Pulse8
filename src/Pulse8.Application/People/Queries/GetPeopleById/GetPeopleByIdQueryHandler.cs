using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Application.People.Queries.GetPeople;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.People.Queries.GetPeopleById;

public class GetPeopleByIdQueryHandler : IRequestHandler<GetPeopleByIdQuery, Result<PeopleDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetPeopleByIdQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<PeopleDto>> Handle(GetPeopleByIdQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<PeopleDto>.Failure("User not authenticated or organization not found.");
        }

        var people = await _context.People
            .Include(p => p.Organization)
            .Include(p => p.Event)
            .Where(p => p.Id == request.Id && 
                       p.OrganizationId == _currentUserService.OrganizationId.Value)
            .Select(p => new PeopleDto
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Email = p.Email,
                Phone = p.Phone,
                Document = p.Document,
                PixKey = p.PixKey,
                Address = p.Address,
                City = p.City,
                State = p.State,
                ZipCode = p.ZipCode,
                BirthDate = p.BirthDate,
                ProfilePicture = p.ProfilePicture,
                Role = p.Role,
                Status = p.Status.ToString(),
                OrganizationId = p.OrganizationId,
                OrganizationName = p.Organization.Name,
                EventId = p.EventId,
                EventName = p.Event.Name
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (people == null)
        {
            return Result<PeopleDto>.Failure("People not found.");
        }

        return Result<PeopleDto>.Success(people);
    }
}
