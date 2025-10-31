using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Promoters.Queries.GetPromoters;

namespace Pulse8.Application.Promoters.Queries.GetPromoterById;

public record GetPromoterByIdQuery : IRequest<Result<PromoterDto>>
{
    public Guid Id { get; init; }
}
