using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Pulse8.Application.Auth.Commands;
using Pulse8.Application.Auth.Queries;
using Pulse8.Application.Auth.Models;
using System.Security.Claims;

namespace Pulse8.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IMediator mediator, ILogger<AuthController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Realiza login do usuário
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginCommand command)
    {
        try
        {
            _logger.LogInformation("Recebida requisição de login para {Email}", command.Email);
            
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState inválido para {Email}", command.Email);
                return BadRequest(ModelState);
            }

            var result = await _mediator.Send(command);
            
            if (result.IsFailure)
            {
                _logger.LogWarning("Login falhou para {Email}: {Error}", command.Email, result.Error);
                return Unauthorized(new { message = result.Error });
            }

            _logger.LogInformation("Login realizado com sucesso para {Email}", command.Email);
            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar login para {Email}", command.Email);
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Registra um novo usuário
    /// </summary>
    [HttpPost("register")]
    public async Task<ActionResult<RegisterResponse>> Register([FromBody] RegisterCommand command)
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
                _logger.LogWarning("Registro falhou para {Email}: {Error}", command.Email, result.Error);
                return BadRequest(new { message = result.Error });
            }

            _logger.LogInformation("Usuário registrado com sucesso: {Email}", command.Email);
            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar registro para {Email}", command.Email);
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Obtém dados do usuário autenticado
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserResponse>> GetMe()
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized(new { message = "Token inválido" });
            }

            var query = new GetMeQuery { UserId = userId };
            var result = await _mediator.Send(query);
            
            if (result.IsFailure)
            {
                _logger.LogWarning("Usuário não encontrado: {UserId}, Erro: {Error}", userId, result.Error);
                return NotFound(new { message = result.Error });
            }

            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao obter dados do usuário");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

}
