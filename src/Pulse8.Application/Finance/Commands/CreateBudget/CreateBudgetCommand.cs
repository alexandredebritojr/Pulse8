using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Finance.Commands.CreateBudget
{
    public class CreateBudgetCommand : IRequest<CreateBudgetResponse>
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string OrganizationId { get; set; } = string.Empty;
    }
}



