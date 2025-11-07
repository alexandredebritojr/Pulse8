using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Promoters.Commands.CreatePromoter;

public class CreatePromoterCommandHandler : IRequestHandler<CreatePromoterCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreatePromoterCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(CreatePromoterCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        // Verificar se o evento existe
        var @event = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == request.EventId && 
                                    e.OrganizationId == _currentUserService.OrganizationId.Value, cancellationToken);

        if (@event == null)
        {
            return Result<Guid>.Failure("Event not found.");
        }

        // Verificar se o usuário existe e pertence à organização
        var user = await _context.Users
            .Include(u => u.UserOrganizations)
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user == null)
        {
            return Result<Guid>.Failure("User not found.");
        }

        // Verificar se o usuário pertence à organização do evento
        var userOrganization = user.UserOrganizations
            .FirstOrDefault(uo => uo.OrganizationId == _currentUserService.OrganizationId.Value);

        if (userOrganization == null)
        {
            return Result<Guid>.Failure("User does not belong to the organization.");
        }

        // Verificar se a campanha existe (se fornecida)
        if (request.MarketingCampaignId.HasValue)
        {
            var campaign = await _context.MarketingCampaigns
                .FirstOrDefaultAsync(c => c.Id == request.MarketingCampaignId.Value && 
                                        c.EventId == request.EventId, cancellationToken);

            if (campaign == null)
            {
                return Result<Guid>.Failure("Marketing campaign not found.");
            }
        }

        // Verificar se já existe um promoter para este usuário neste evento
        var existingPromoter = await _context.Promoters
            .FirstOrDefaultAsync(ep => ep.EventId == request.EventId && 
                                     ep.UserId == request.UserId, cancellationToken);

        if (existingPromoter != null)
        {
            return Result<Guid>.Failure("Este usuário já é promoter deste evento.");
        }

        var promoter = new Promoter
        {
            PromoterCode = request.PromoterCode,
            UTMCode = request.UTMCode,
            CommissionRate = request.CommissionRate,
            TotalSales = request.TotalSales ?? 0,
            TotalCommission = 0,
            Status = PromoterStatus.Active,
            EventId = request.EventId,
            UserId = request.UserId,
            MarketingCampaignId = request.MarketingCampaignId
        };

        _context.Promoters.Add(promoter);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(promoter.Id);
    }
}

