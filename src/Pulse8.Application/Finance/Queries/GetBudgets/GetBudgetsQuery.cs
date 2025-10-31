using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Finance.Queries.GetBudgets
{
    public class GetBudgetsQuery : IRequest<GetBudgetsResponse>
    {
        public string OrganizationId { get; set; } = string.Empty;
        public string? SearchTerm { get; set; }
        public string? StatusFilter { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}



