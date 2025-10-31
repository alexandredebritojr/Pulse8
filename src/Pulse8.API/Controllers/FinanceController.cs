using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pulse8.Application.Finance.Commands.CreateExpense;
using Pulse8.Application.Finance.Commands.UpdateExpense;
using Pulse8.Application.Finance.Commands.DeleteExpense;
using Pulse8.Application.Finance.Queries.GetExpenses;
using Pulse8.Application.Finance.Queries.GetAllExpenses;
using Pulse8.Application.Finance.Queries.GetExpenseById;
using Pulse8.Application.Finance.Commands.CreateRevenue;
using Pulse8.Application.Finance.Commands.UpdateRevenue;
using Pulse8.Application.Finance.Commands.DeleteRevenue;
using Pulse8.Application.Finance.Queries.GetRevenue;
using Pulse8.Application.Finance.Queries.GetRevenueById;
using Pulse8.Application.Finance.DTOs;

namespace Pulse8.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FinanceController : ControllerBase
{
    private readonly IMediator _mediator;

    public FinanceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtém lista de todas as despesas com paginação e filtros
    /// </summary>
    [HttpGet("expenses")]
    public async Task<ActionResult<GetAllExpensesResponse>> GetExpenses([FromQuery] GetAllExpensesQuery query)
    {
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém uma despesa específica por ID
    /// </summary>
    [HttpGet("expenses/{id}")]
    public async Task<ActionResult<Pulse8.Application.Finance.DTOs.ExpenseDto>> GetExpenseById(Guid id)
    {
        var query = new GetExpenseByIdQuery { Id = id };
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Cria uma nova despesa para um evento
    /// </summary>
    [HttpPost("expenses")]
    public async Task<ActionResult<Guid>> CreateExpense(CreateExpenseCommand command)
    {
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(GetExpenses), new { id = result.Value }, result.Value);
    }

    /// <summary>
    /// Atualiza uma despesa existente
    /// </summary>
    [HttpPut("expenses/{id}")]
    public async Task<ActionResult<Guid>> UpdateExpense(Guid id, [FromBody] UpdateExpenseCommand command)
    {
        Console.WriteLine($"🔍 UpdateExpense: URL ID = {id}");
        Console.WriteLine($"🔍 UpdateExpense: Command ID = {command.Id}");
        Console.WriteLine($"🔍 UpdateExpense: Command = {System.Text.Json.JsonSerializer.Serialize(command)}");
        
        if (id != command.Id)
        {
            Console.WriteLine($"❌ ID mismatch: URL ID ({id}) != Command ID ({command.Id})");
            return BadRequest($"ID mismatch: URL ID ({id}) != Command ID ({command.Id})");
        }

        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Exclui uma despesa
    /// </summary>
    [HttpDelete("expenses/{id}")]
    public async Task<ActionResult<Guid>> DeleteExpense(Guid id)
    {
        var command = new DeleteExpenseCommand { Id = id };
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém lista de receitas com paginação e filtros
    /// </summary>
    [HttpGet("revenue")]
    public async Task<ActionResult<GetRevenueResponse>> GetRevenue([FromQuery] GetRevenueQuery query)
    {
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém uma receita específica por ID
    /// </summary>
    [HttpGet("revenue/{id}")]
    public async Task<ActionResult<Pulse8.Application.Finance.Queries.GetRevenue.RevenueDto>> GetRevenueById(Guid id)
    {
        var query = new GetRevenueByIdQuery { Id = id };
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Cria uma nova receita
    /// </summary>
    [HttpPost("revenue")]
    public async Task<ActionResult<Guid>> CreateRevenue(CreateRevenueCommand command)
    {
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(GetRevenue), new { id = result.Value }, result.Value);
    }

    /// <summary>
    /// Atualiza uma receita existente
    /// </summary>
    [HttpPut("revenue/{id}")]
    public async Task<ActionResult<Guid>> UpdateRevenue(Guid id, UpdateRevenueCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest("ID mismatch");
        }

        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Exclui uma receita
    /// </summary>
    [HttpDelete("revenue/{id}")]
    public async Task<ActionResult<Guid>> DeleteRevenue(Guid id)
    {
        var command = new DeleteRevenueCommand { Id = id };
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

}
