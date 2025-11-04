using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Events.Queries.GetEvents;

public class GetEventsQueryHandler : IRequestHandler<GetEventsQuery, Result<GetEventsResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetEventsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<GetEventsResponse>> Handle(GetEventsQuery request, CancellationToken cancellationToken)
    {
        Console.WriteLine($"🔍 GetEventsQueryHandler: Status={request.Status}, SearchTerm={request.SearchTerm}");
        
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<GetEventsResponse>.Failure("User not authenticated or organization not found.");
        }

        // Tentar verificar se o usuário é um Promoter (apenas se conseguirmos obter o UserId)
        var userIdString = _currentUserService.UserId;
        var isPromoter = false;
        Guid? userId = null;
        
        if (!string.IsNullOrEmpty(userIdString) && Guid.TryParse(userIdString, out var parsedUserId))
        {
            userId = parsedUserId;
            Console.WriteLine($"✅ GetEventsQueryHandler: UserId parsed successfully: {userId}");
            
            var userOrganization = await _context.UserOrganizations
                .FirstOrDefaultAsync(uo => uo.UserId == userId.Value && 
                                          uo.OrganizationId == _currentUserService.OrganizationId.Value && 
                                          uo.Status == UserOrganizationStatus.Active, 
                                   cancellationToken);

            isPromoter = userOrganization != null && userOrganization.Type == UserOrganizationType.Promoter;
            
            Console.WriteLine($"🔍 GetEventsQueryHandler: IsPromoter: {isPromoter}");
        }
        else
        {
            Console.WriteLine($"⚠️ GetEventsQueryHandler: Não foi possível obter UserId. UserId: '{userIdString}'. Continuando sem filtro de Promoter.");
        }

        var query = _context.Events
            .Where(e => e.OrganizationId == _currentUserService.OrganizationId.Value);

        // Se o usuário é Promoter, filtrar apenas eventos onde ele está associado como promoter
        if (isPromoter && userId.HasValue)
        {
            query = query.Where(e => _context.Promoters
                .Any(p => p.EventId == e.Id && p.UserId == userId.Value));
        }

        // Apply filters
        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            var searchTermLower = request.SearchTerm.ToLower();
            Console.WriteLine($"🔍 Buscando por: '{request.SearchTerm}' (lowercase: '{searchTermLower}')");
            
            // Busca case-insensitive usando EF.Functions.Like com ToLower
            query = query.Where(e => EF.Functions.Like(e.Name.ToLower(), $"%{searchTermLower}%") || 
                                   EF.Functions.Like(e.Description.ToLower(), $"%{searchTermLower}%") ||
                                   EF.Functions.Like(e.Location.ToLower(), $"%{searchTermLower}%"));
        }

        var statusEnum = request.GetStatusEnum();
        if (statusEnum.HasValue)
        {
            Console.WriteLine($"🔍 Filtrando por status: {request.Status} -> {statusEnum.Value}");
            query = query.Where(e => e.Status == statusEnum.Value);
        }
        else if (!string.IsNullOrEmpty(request.Status))
        {
            Console.WriteLine($"🔍 Status inválido: {request.Status}");
        }

        if (request.StartDate.HasValue)
        {
            query = query.Where(e => e.StartDate >= request.StartDate.Value);
        }

        if (request.EndDate.HasValue)
        {
            query = query.Where(e => e.EndDate <= request.EndDate.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        Console.WriteLine($"🔍 Total de eventos encontrados: {totalCount}");

        // Apply sorting
        query = request.SortBy?.ToLower() switch
        {
            "name" => request.SortDescending ? query.OrderByDescending(e => e.Name) : query.OrderBy(e => e.Name),
            "startdate" => request.SortDescending ? query.OrderByDescending(e => e.StartDate) : query.OrderBy(e => e.StartDate),
            "enddate" => request.SortDescending ? query.OrderByDescending(e => e.EndDate) : query.OrderBy(e => e.EndDate),
            _ => request.SortDescending ? query.OrderByDescending(e => e.StartDate) : query.OrderBy(e => e.StartDate)
        };

        // Apply pagination
        var events = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(e => new GetEventById.EventDto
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
            .ToListAsync(cancellationToken);

        Console.WriteLine($"🔍 Eventos retornados: {events.Count}");
        foreach (var evt in events)
        {
            Console.WriteLine($"🔍 Evento: {evt.Name} - Status: {evt.Status}");
        }

        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        var response = new GetEventsResponse
        {
            Events = events,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalPages = totalPages
        };
        
        Console.WriteLine($"🔍 Response: TotalCount={response.TotalCount}, EventsCount={response.Events.Count}");

        return Result<GetEventsResponse>.Success(response);
    }
}
