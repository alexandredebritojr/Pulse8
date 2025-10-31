using MediatR;

namespace Pulse8.Application.Finance.Commands.UpdateBudget
{
    public class UpdateBudgetCommand : IRequest<UpdateBudgetResponse>
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string OrganizationId { get; set; } = string.Empty;
    }
}



