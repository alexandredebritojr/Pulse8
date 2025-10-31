using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pulse8.Application.People.Commands.CreatePeople;
using Pulse8.Application.People.Commands.UpdatePeople;
using Pulse8.Application.People.Commands.DeletePeople;
using Pulse8.Application.People.Queries.GetPeople;
using Pulse8.Application.People.Queries.GetPeopleById;

namespace Pulse8.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PeopleController : ControllerBase
{
    private readonly IMediator _mediator;

    public PeopleController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtém lista de pessoas com paginação e filtros
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<GetPeopleResponse>> GetPeople([FromQuery] GetPeopleQuery query)
    {
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém uma pessoa por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<PeopleDto>> GetPeopleById(Guid id)
    {
        var query = new GetPeopleByIdQuery { Id = id };
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Cria uma nova pessoa
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Guid>> CreatePeople(CreatePeopleCommand command)
    {
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(GetPeople), new { id = result.Value }, result.Value);
    }

    /// <summary>
    /// Atualiza uma pessoa existente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Guid>> UpdatePeople(Guid id, UpdatePeopleCommand command)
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
    /// Exclui uma pessoa
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<Guid>> DeletePeople(Guid id)
    {
        var command = new DeletePeopleCommand { Id = id };
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }
}
