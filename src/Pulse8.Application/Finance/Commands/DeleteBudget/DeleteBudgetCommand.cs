using MediatR;

namespace Pulse8.Application.Finance.Commands.DeleteBudget
{
    public class DeleteBudgetCommand : IRequest<DeleteBudgetResponse>
    {
        public string Id { get; set; } = string.Empty;
    }
}



