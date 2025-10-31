using MediatR;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Finance.Commands.UpdateRevenue;

public class UpdateRevenueCommandHandler : IRequestHandler<UpdateRevenueCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateRevenueCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(UpdateRevenueCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var revenue = await _context.Revenues.FindAsync(request.Id);
            if (revenue == null)
            {
                return Result<Guid>.Failure("Receita não encontrada");
            }

            revenue.Source = request.Source;
            revenue.Amount = request.Amount;
            revenue.Date = request.Date.Kind == DateTimeKind.Utc ? request.Date : DateTime.SpecifyKind(request.Date, DateTimeKind.Utc);
            revenue.Reference = request.Reference;
            revenue.Notes = request.Notes;
            revenue.EventId = request.EventId;

            _context.Revenues.Update(revenue);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(revenue.Id);
        }
        catch (Exception ex)
        {
            return Result<Guid>.Failure($"Erro ao atualizar receita: {ex.Message}");
        }
    }
}
