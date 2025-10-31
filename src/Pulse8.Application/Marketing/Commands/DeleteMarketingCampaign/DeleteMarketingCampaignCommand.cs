using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Marketing.Commands.DeleteMarketingCampaign;

public record DeleteMarketingCampaignCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; init; }
}







