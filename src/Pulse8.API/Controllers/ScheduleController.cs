using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pulse8.Application.Schedules.Commands.CreateSchedule;
using Pulse8.Application.Schedules.Commands.UpdateSchedule;
using Pulse8.Application.Schedules.Commands.DeleteSchedule;
using Pulse8.Application.Schedules.Queries.GetSchedules;
using Pulse8.Application.Schedules.Queries.GetScheduleById;

namespace Pulse8.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ScheduleController : ControllerBase
{
    private readonly IMediator _mediator;

    public ScheduleController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtém lista de agendamentos com paginação e filtros
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<GetSchedulesResponse>> GetSchedules([FromQuery] GetSchedulesQuery query)
    {
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém um agendamento por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ScheduleDto>> GetScheduleById(Guid id)
    {
        var query = new GetScheduleByIdQuery { Id = id };
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Cria um novo agendamento
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateSchedule(CreateScheduleCommand command)
    {
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(GetSchedules), new { id = result.Value }, result.Value);
    }

    /// <summary>
    /// Atualiza um agendamento existente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Guid>> UpdateSchedule(Guid id, UpdateScheduleCommand command)
    {
        command = command with { Id = id };

        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Exclui um agendamento
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<Guid>> DeleteSchedule(Guid id)
    {
        var command = new DeleteScheduleCommand { Id = id };
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }
}
