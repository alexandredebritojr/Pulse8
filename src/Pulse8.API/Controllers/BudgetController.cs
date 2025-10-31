using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pulse8.Application.Finance.Commands.CreateBudget;
using Pulse8.Application.Finance.Commands.UpdateBudget;
using Pulse8.Application.Finance.Commands.DeleteBudget;
using Pulse8.Application.Finance.Queries.GetBudgets;
using Pulse8.Application.Finance.Queries.GetBudgetById;

namespace Pulse8.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BudgetController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BudgetController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetBudgets([FromQuery] GetBudgetsQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBudget([FromBody] CreateBudgetCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBudgetById(string id)
        {
            var query = new GetBudgetByIdQuery { Id = id };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBudget(string id, [FromBody] UpdateBudgetCommand command)
        {
            command.Id = id;
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBudget(string id)
        {
            var command = new DeleteBudgetCommand { Id = id };
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
