using MediatR;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Finance.Commands.DeleteRevenue;

public class DeleteRevenueCommandHandler : IRequestHandler<DeleteRevenueCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public DeleteRevenueCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(DeleteRevenueCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var revenue = await _context.Revenues.FindAsync(request.Id);
            if (revenue == null)
            {
                return Result<Guid>.Failure("Receita não encontrada");
            }

            _context.Revenues.Remove(revenue);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(revenue.Id);
        }
        catch (Exception ex)
        {
            return Result<Guid>.Failure($"Erro ao excluir receita: {ex.Message}");
        }
    }
}
