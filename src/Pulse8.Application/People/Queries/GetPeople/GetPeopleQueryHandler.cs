using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.People.Queries.GetPeople;

public class GetPeopleQueryHandler : IRequestHandler<GetPeopleQuery, Result<GetPeopleResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetPeopleQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<GetPeopleResponse>> Handle(GetPeopleQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<GetPeopleResponse>.Failure("User not authenticated or organization not found.");
        }

        var query = _context.People
            .Include(p => p.Organization)
            .Include(p => p.Event)
            .Where(p => p.OrganizationId == _currentUserService.OrganizationId.Value);

        // Apply filters
        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLower();
            query = query.Where(p => 
                EF.Functions.Like(p.FirstName.ToLower(), $"%{searchTerm}%") ||
                EF.Functions.Like(p.LastName.ToLower(), $"%{searchTerm}%") ||
                EF.Functions.Like(p.Email.ToLower(), $"%{searchTerm}%") ||
                EF.Functions.Like(p.Phone.ToLower(), $"%{searchTerm}%") ||
                EF.Functions.Like(p.Document.ToLower(), $"%{searchTerm}%") ||
                EF.Functions.Like(p.Role.ToLower(), $"%{searchTerm}%"));
        }

        if (request.EventId.HasValue)
        {
            query = query.Where(p => p.EventId == request.EventId.Value);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            if (Enum.TryParse<PersonStatus>(request.Status, true, out var statusEnum))
            {
                query = query.Where(p => p.Status == statusEnum);
            }
        }

        if (!string.IsNullOrEmpty(request.Role))
        {
            query = query.Where(p => p.Role == request.Role);
        }

        if (!string.IsNullOrEmpty(request.City))
        {
            query = query.Where(p => p.City == request.City);
        }

        if (!string.IsNullOrEmpty(request.State))
        {
            query = query.Where(p => p.State == request.State);
        }

        // Apply sorting
        query = request.SortBy?.ToLower() switch
        {
            "firstname" => request.SortDescending ? query.OrderByDescending(p => p.FirstName) : query.OrderBy(p => p.FirstName),
            "lastname" => request.SortDescending ? query.OrderByDescending(p => p.LastName) : query.OrderBy(p => p.LastName),
            "email" => request.SortDescending ? query.OrderByDescending(p => p.Email) : query.OrderBy(p => p.Email),
            "role" => request.SortDescending ? query.OrderByDescending(p => p.Role) : query.OrderBy(p => p.Role),
            "status" => request.SortDescending ? query.OrderByDescending(p => p.Status) : query.OrderBy(p => p.Status),
            "city" => request.SortDescending ? query.OrderByDescending(p => p.City) : query.OrderBy(p => p.City),
            "state" => request.SortDescending ? query.OrderByDescending(p => p.State) : query.OrderBy(p => p.State),
            _ => request.SortDescending ? query.OrderByDescending(p => p.FirstName) : query.OrderBy(p => p.FirstName)
        };

        var totalCount = await query.CountAsync(cancellationToken);

        var people = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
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
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        var response = new GetPeopleResponse
        {
            People = people,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalPages = totalPages
        };

        return Result<GetPeopleResponse>.Success(response);
    }
}
