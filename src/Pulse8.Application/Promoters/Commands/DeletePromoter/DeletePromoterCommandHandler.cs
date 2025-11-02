using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Promoters.Commands.DeletePromoter;

public class DeletePromoterCommandHandler : IRequestHandler<DeletePromoterCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeletePromoterCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(DeletePromoterCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        var promoter = await _context.Promoters
            .Include(ep => ep.Event)
            .FirstOrDefaultAsync(ep => ep.Id == request.Id && ep.Event.OrganizationId == _currentUserService.OrganizationId, cancellationToken);

        if (promoter == null)
        {
            return Result<Guid>.Failure("Promoter not found or does not belong to your organization.");
        }

        // Verificar se o promoter tem vendas registradas
        if (promoter.TotalSales > 0)
        {
            return Result<Guid>.Failure("Não é possível excluir um promoter que possui vendas registradas.");
        }

        // Hard delete - Remover o registro do banco de dados
        _context.Promoters.Remove(promoter);

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(promoter.Id);
    }
}

