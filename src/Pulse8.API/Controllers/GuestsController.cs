using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pulse8.Application.Guests.Commands.CreateGuest;
using Pulse8.Application.Guests.Commands.UpdateGuest;
using Pulse8.Application.Guests.Commands.DeleteGuest;
using Pulse8.Application.Guests.Queries.GetGuests;
using Pulse8.Application.Guests.Queries.GetAllGuests;
using Pulse8.Application.Guests.Queries.GetGuestById;

namespace Pulse8.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GuestsController : ControllerBase
{
    private readonly IMediator _mediator;

    public GuestsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtém lista de todos os convidados da organização com paginação e filtros
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<GetAllGuestsResponse>> GetAllGuests([FromQuery] GetAllGuestsQuery query)
    {
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém lista de convidados de um evento específico com paginação e filtros
    /// </summary>
    [HttpGet("event/{eventId}")]
    public async Task<ActionResult<GetGuestsResponse>> GetGuestsByEvent(Guid eventId, [FromQuery] GetGuestsQuery query)
    {
        query = query with { EventId = eventId };
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém um convidado específico por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Pulse8.Application.Guests.Queries.GetGuests.GuestDto>> GetGuestById(Guid id)
    {
        var query = new GetGuestByIdQuery { Id = id };
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return NotFound(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Cria um novo convidado para um evento
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateGuest(CreateGuestCommand command)
    {
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(GetAllGuests), new { id = result.Value }, result.Value);
    }

    /// <summary>
    /// Atualiza um convidado existente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Guid>> UpdateGuest(Guid id, UpdateGuestCommand command)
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
    /// Exclui um convidado
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<Guid>> DeleteGuest(Guid id)
    {
        var command = new DeleteGuestCommand { Id = id };
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

}
