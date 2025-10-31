using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pulse8.Application.Organizations.Commands.CreateOrganization;
using Pulse8.Application.Organizations.Commands.UpdateOrganization;
using Pulse8.Application.Organizations.Commands.DeleteOrganization;
using Pulse8.Application.Organizations.Queries.GetOrganizations;
using Pulse8.Application.Organizations.Queries.GetOrganizationById;

namespace Pulse8.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrganizationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrganizationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtém lista de organizações com paginação e filtros
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<GetOrganizationsResponse>> GetOrganizations([FromQuery] GetOrganizationsQuery query)
    {
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém uma organização por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<OrganizationDto>> GetOrganizationById(Guid id)
    {
        var query = new GetOrganizationByIdQuery { Id = id };
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return NotFound(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Cria uma nova organização
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateOrganization(CreateOrganizationCommand command)
    {
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(GetOrganizationById), new { id = result.Value }, result.Value);
    }

    /// <summary>
    /// Atualiza uma organização existente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Guid>> UpdateOrganization(Guid id, UpdateOrganizationCommand command)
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
    /// Exclui uma organização
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<Guid>> DeleteOrganization(Guid id)
    {
        var command = new DeleteOrganizationCommand { Id = id };
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }
}
