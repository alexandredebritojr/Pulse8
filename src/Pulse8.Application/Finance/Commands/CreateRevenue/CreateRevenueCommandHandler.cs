using MediatR;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Finance.Commands.CreateRevenue;

public class CreateRevenueCommandHandler : IRequestHandler<CreateRevenueCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateRevenueCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(CreateRevenueCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var revenue = new Revenue
            {
                Id = Guid.NewGuid(),
                Source = request.Source,
                Amount = request.Amount,
                Date = request.Date.Kind == DateTimeKind.Utc ? request.Date : DateTime.SpecifyKind(request.Date, DateTimeKind.Utc),
                Reference = request.Reference,
                Notes = request.Notes,
                EventId = request.EventId,
                OrganizationId = _currentUserService.OrganizationId!.Value
            };

            _context.Revenues.Add(revenue);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(revenue.Id);
        }
        catch (Exception ex)
        {
            return Result<Guid>.Failure($"Erro ao criar receita: {ex.Message}");
        }
    }
}
