using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pulse8.Application.Promoters.Commands.CreatePromoter;
using Pulse8.Application.Promoters.Commands.UpdatePromoter;
using Pulse8.Application.Promoters.Commands.DeletePromoter;
using Pulse8.Application.Promoters.Queries.GetPromoters;
using Pulse8.Application.Promoters.Queries.GetAllPromoters;
using Pulse8.Application.Promoters.Queries.GetPromoterById;

namespace Pulse8.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PromotersController : ControllerBase
{
    private readonly IMediator _mediator;

    public PromotersController(IMediator mediator)
    {
        _mediator = mediator;
    }


    /// <summary>
    /// Obtém lista de todos os promoters da organização com paginação e filtros
    /// </summary>
    [HttpGet("all")]
    public async Task<ActionResult<GetAllPromotersResponse>> GetAllPromoters([FromQuery] GetAllPromotersQuery query)
    {
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém um promoter específico por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Pulse8.Application.Promoters.Queries.GetAllPromoters.PromoterDto>> GetPromoterById(Guid id)
    {
        var query = new GetPromoterByIdQuery { Id = id };
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return NotFound(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Cria um novo promoter para um evento
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Guid>> CreatePromoter(CreatePromoterCommand command)
    {
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(GetAllPromoters), new { id = result.Value }, result.Value);
    }

    /// <summary>
    /// Atualiza um promoter existente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Guid>> UpdatePromoter(Guid id, UpdatePromoterCommand command)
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
    /// Exclui um promoter
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<Guid>> DeletePromoter(Guid id)
    {
        var command = new DeletePromoterCommand { Id = id };
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }
}
