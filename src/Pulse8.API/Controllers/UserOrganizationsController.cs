using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pulse8.Application.Users.Commands.CreateUserOrganization;
using Pulse8.Application.Users.Queries.GetUserOrganizations;

namespace Pulse8.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserOrganizationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserOrganizationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtém lista de associações usuário-organização com paginação e filtros
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<GetUserOrganizationsResponse>> GetUserOrganizations([FromQuery] GetUserOrganizationsQuery query)
    {
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Cria uma nova associação usuário-organização
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateUserOrganization(CreateUserOrganizationCommand command)
    {
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(GetUserOrganizations), new { id = result.Value }, result.Value);
    }

}
