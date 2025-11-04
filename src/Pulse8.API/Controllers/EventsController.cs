using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pulse8.Application.Events.Commands.CreateEvent;
using Pulse8.Application.Events.Commands.UpdateEvent;
using Pulse8.Application.Events.Commands.DeleteEvent;
using Pulse8.Application.Events.Queries.GetEvents;
using Pulse8.Application.Events.Queries.GetEventById;

namespace Pulse8.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EventsController : ControllerBase
{
    private readonly IMediator _mediator;

    public EventsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtém lista de eventos com paginação e filtros
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<GetEventsResponse>> GetEvents([FromQuery] GetEventsQuery query)
    {
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém um evento por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<EventDto>> GetEventById(Guid id)
    {
        var query = new GetEventByIdQuery { Id = id };
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return NotFound(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Cria um novo evento
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateEvent(CreateEventCommand command)
    {
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(GetEventById), new { id = result.Value }, result.Value);
    }

    /// <summary>
    /// Atualiza um evento existente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Guid>> UpdateEvent(Guid id, UpdateEventCommand command)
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
    /// Exclui um evento
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<Guid>> DeleteEvent(Guid id)
    {
        var command = new DeleteEventCommand { Id = id };
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }
}
