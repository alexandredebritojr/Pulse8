using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Organizations.Queries.GetOrganizationById;

public class GetOrganizationByIdQueryHandler : IRequestHandler<GetOrganizationByIdQuery, Result<OrganizationDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetOrganizationByIdQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<OrganizationDto>> Handle(GetOrganizationByIdQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return Result<OrganizationDto>.Failure("User not authenticated.");
        }

        var organization = await _context.Organizations
            .Where(o => o.Id == request.Id )
            .Select(o => new OrganizationDto
            {
                Id = o.Id,
                Name = o.Name,
                Cnpj = o.Cnpj,
                Address = o.Address,
                City = o.City,
                State = o.State,
                ZipCode = o.ZipCode,
                Phone = o.Phone,
                Email = o.Email,
                IsActive = o.IsActive,
                CreatedAt = o.CreatedAt,
                UpdatedAt = o.UpdatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (organization == null)
        {
            return Result<OrganizationDto>.Failure("Organization not found.");
        }

        return Result<OrganizationDto>.Success(organization);
    }
}

