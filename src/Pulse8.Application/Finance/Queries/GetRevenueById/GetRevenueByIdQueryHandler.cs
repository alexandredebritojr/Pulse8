using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Finance.Queries.GetRevenue;

namespace Pulse8.Application.Finance.Queries.GetRevenueById;

public class GetRevenueByIdQueryHandler : IRequestHandler<GetRevenueByIdQuery, Result<RevenueDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetRevenueByIdQueryHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<RevenueDto>> Handle(GetRevenueByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var revenue = await _context.Revenues
                .Include(r => r.Event)
                .Include(r => r.Organization)
                .FirstOrDefaultAsync(r => r.Id == request.Id && 
                                        r.OrganizationId == _currentUserService.OrganizationId.Value, cancellationToken);

            if (revenue == null)
            {
                return Result<RevenueDto>.Failure("Receita não encontrada");
            }

            var revenueDto = new RevenueDto
            {
                Id = revenue.Id,
                Source = revenue.Source,
                Amount = revenue.Amount,
                Date = revenue.Date,
                Reference = revenue.Reference,
                Notes = revenue.Notes,
                EventId = revenue.EventId,
                EventName = revenue.Event.Name,
                OrganizationId = revenue.OrganizationId,
                OrganizationName = revenue.Organization.Name
            };

            return Result<RevenueDto>.Success(revenueDto);
        }
        catch (Exception ex)
        {
            return Result<RevenueDto>.Failure($"Erro ao buscar receita: {ex.Message}");
        }
    }
}
