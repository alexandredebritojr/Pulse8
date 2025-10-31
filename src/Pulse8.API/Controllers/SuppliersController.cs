using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Suppliers.Commands.CreateSupplier;
using Pulse8.Application.Suppliers.Commands.UpdateSupplier;
using Pulse8.Application.Suppliers.Commands.DeleteSupplier;
using Pulse8.Application.Suppliers.Queries.GetSuppliers;
using Pulse8.Application.Suppliers.Queries.GetSupplierById;

namespace Pulse8.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUserService;

    public SuppliersController(IMediator mediator, ICurrentUserService currentUserService)
    {
        _mediator = mediator;
        _currentUserService = currentUserService;
    }

    /// <summary>
    /// Obtém lista de fornecedores com paginação e filtros
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<GetSuppliersResponse>> GetSuppliers([FromQuery] GetSuppliersQuery query)
    {
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém um fornecedor por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<SupplierDto>> GetSupplierById(Guid id)
    {
        var query = new GetSupplierByIdQuery { Id = id };
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return NotFound(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Cria um novo fornecedor
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateSupplier(CreateSupplierCommand command)
    {
        // Preencher OrganizationId do usuário autenticado
        if (_currentUserService.OrganizationId.HasValue)
        {
            command = command with { OrganizationId = _currentUserService.OrganizationId.Value };
        }
        else
        {
            return BadRequest("User organization not found.");
        }

        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(GetSuppliers), new { id = result.Value }, result.Value);
    }

    /// <summary>
    /// Atualiza um fornecedor existente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Guid>> UpdateSupplier(Guid id, UpdateSupplierCommand command)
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
    /// Exclui um fornecedor
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<Guid>> DeleteSupplier(Guid id)
    {
        var command = new DeleteSupplierCommand { Id = id };
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }
}
