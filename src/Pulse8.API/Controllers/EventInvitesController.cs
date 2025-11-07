using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pulse8.Application.Events.Commands;
using Pulse8.Application.Events.Queries;
using Pulse8.Application.Auth.Commands;
using System.Security.Claims;

namespace Pulse8.API.Controllers;

[ApiController]
[Route("api/events/{eventId}/invites")]
[Authorize]
public class EventInvitesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<EventInvitesController> _logger;

    public EventInvitesController(IMediator mediator, ILogger<EventInvitesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Lista todos os convites de um evento
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<GetEventInvitesResponse>> GetEventInvites(Guid eventId)
    {
        try
        {
            var query = new GetEventInvitesQuery { EventId = eventId };
            var result = await _mediator.Send(query);

            if (result.IsFailure)
            {
                return BadRequest(new { message = result.Error });
            }

            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao listar convites do evento {EventId}", eventId);
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Cria um novo convite para um evento
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<CreateEventInviteResponse>> CreateEventInvite(
        Guid eventId,
        [FromBody] CreateEventInviteCommand command)
    {
        try
        {
            command.EventId = eventId;

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _mediator.Send(command);

            if (result.IsFailure)
            {
                _logger.LogWarning("Falha ao criar convite: {Error}", result.Error);
                return BadRequest(new { message = result.Error });
            }

            _logger.LogInformation("Convite criado com sucesso para evento {EventId}", eventId);
            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar convite para evento {EventId}", eventId);
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Cancela um convite
    /// </summary>
    [HttpDelete("{inviteId}")]
    public async Task<ActionResult<CancelEventInviteResponse>> CancelEventInvite(
        Guid eventId,
        Guid inviteId)
    {
        try
        {
            var command = new CancelEventInviteCommand { InviteId = inviteId };
            var result = await _mediator.Send(command);

            if (result.IsFailure)
            {
                _logger.LogWarning("Falha ao cancelar convite: {Error}", result.Error);
                return BadRequest(new { message = result.Error });
            }

            _logger.LogInformation("Convite cancelado com sucesso: {InviteId}", inviteId);
            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao cancelar convite {InviteId}", inviteId);
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }
}

[ApiController]
[Route("api/invites")]
public class InvitesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<InvitesController> _logger;

    public InvitesController(IMediator mediator, ILogger<InvitesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Valida um token de convite (público)
    /// </summary>
    [HttpGet("validate/{token}")]
    [AllowAnonymous]
    public async Task<ActionResult<ValidateInviteTokenResponse>> ValidateToken(string token)
    {
        try
        {
            var query = new ValidateInviteTokenQuery { Token = token };
            var result = await _mediator.Send(query);

            if (result.IsFailure)
            {
                return BadRequest(new { message = result.Error });
            }

            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao validar token: {Token}", token);
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Registra um novo usuário usando um convite (público)
    /// </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<RegisterResponse>> RegisterWithInvite(
        [FromBody] RegisterWithInviteCommand command)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _mediator.Send(command);

            if (result.IsFailure)
            {
                _logger.LogWarning("Falha ao registrar com convite: {Error}", result.Error);
                return BadRequest(new { message = result.Error });
            }

            _logger.LogInformation("Registro com convite realizado com sucesso");
            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao registrar com convite");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Aceita um convite (requer autenticação)
    /// </summary>
    [HttpPost("accept")]
    [Authorize]
    public async Task<ActionResult<AcceptEventInviteResponse>> AcceptInvite(
        [FromBody] AcceptEventInviteCommand command)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _mediator.Send(command);

            if (result.IsFailure)
            {
                _logger.LogWarning("Falha ao aceitar convite: {Error}", result.Error);
                return BadRequest(new { message = result.Error });
            }

            _logger.LogInformation("Convite aceito com sucesso");
            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao aceitar convite");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }
}



