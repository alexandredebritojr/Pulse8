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
                _logger.LogWarning("Registro falhou para {UserEmail}: {Error}", command.UserEmail, result.Error);
                return BadRequest(new { message = result.Error });
            }

            _logger.LogInformation("Usuário registrado com sucesso: {UserEmail}", command.UserEmail);
            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar registro para {UserEmail}", command.UserEmail);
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

    /// <summary>
    /// Solicita recuperação de senha
    /// </summary>
    [HttpPost("forgot-password")]
    public async Task<ActionResult<ForgotPasswordResponse>> ForgotPassword([FromBody] ForgotPasswordCommand command)
    {
        try
        {
            _logger.LogInformation("Recebida solicitação de recuperação de senha para {Email}", command.Email);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState inválido para {Email}", command.Email);
                return BadRequest(ModelState);
            }

            var result = await _mediator.Send(command);
            
            if (result.IsFailure)
            {
                _logger.LogWarning("Recuperação de senha falhou para {Email}: {Error}", command.Email, result.Error);
                return BadRequest(new { message = result.Error });
            }

            _logger.LogInformation("Recuperação de senha processada com sucesso para {Email}", command.Email);
            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar recuperação de senha para {Email}", command.Email);
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Altera a senha do usuário autenticado
    /// </summary>
    [HttpPost("change-password")]
    [Authorize]
    public async Task<ActionResult<ChangePasswordResponse>> ChangePassword([FromBody] ChangePasswordCommand command)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized(new { message = "Token inválido" });
            }

            command.UserId = userId;

            _logger.LogInformation("Recebida solicitação de alteração de senha para usuário {UserId}", userId);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState inválido para alteração de senha do usuário {UserId}", userId);
                return BadRequest(ModelState);
            }

            var result = await _mediator.Send(command);
            
            if (result.IsFailure)
            {
                _logger.LogWarning("Alteração de senha falhou para usuário {UserId}: {Error}", userId, result.Error);
                return BadRequest(new { message = result.Error });
            }

            _logger.LogInformation("Senha alterada com sucesso para usuário {UserId}", userId);
            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar alteração de senha");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Realiza login usando Google OAuth
    /// </summary>
    [HttpPost("oauth/google")]
    public async Task<ActionResult<LoginResponse>> GoogleOAuthLogin([FromBody] GoogleOAuthLoginCommand command)
    {
        try
        {
            _logger.LogInformation("Recebida requisição de login OAuth do Google");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState inválido para login OAuth do Google");
                return BadRequest(ModelState);
            }

            var result = await _mediator.Send(command);
            
            if (result.IsFailure)
            {
                _logger.LogWarning("Login OAuth do Google falhou: {Error}", result.Error);
                return Unauthorized(new { message = result.Error });
            }

            _logger.LogInformation("Login OAuth do Google realizado com sucesso");
            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar login OAuth do Google");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Realiza login usando Instagram OAuth
    /// </summary>
    [HttpPost("oauth/instagram")]
    public async Task<ActionResult<LoginResponse>> InstagramOAuthLogin([FromBody] InstagramOAuthLoginCommand command)
    {
        try
        {
            _logger.LogInformation("Recebida requisição de login OAuth do Instagram");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState inválido para login OAuth do Instagram");
                return BadRequest(ModelState);
            }

            var result = await _mediator.Send(command);
            
            if (result.IsFailure)
            {
                _logger.LogWarning("Login OAuth do Instagram falhou: {Error}", result.Error);
                return Unauthorized(new { message = result.Error });
            }

            _logger.LogInformation("Login OAuth do Instagram realizado com sucesso");
            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar login OAuth do Instagram");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Valida dados OAuth do Google (sem fazer login)
    /// Usado para verificar se o usuário existe e obter dados para preencher o cadastro
    /// </summary>
    [HttpPost("oauth/google/validate")]
    public async Task<ActionResult<object>> ValidateGoogleOAuth([FromBody] ValidateGoogleOAuthCommand command)
    {
        try
        {
            _logger.LogInformation("Recebida requisição de validação OAuth do Google");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState inválido para validação OAuth do Google");
                return BadRequest(ModelState);
            }

            var result = await _mediator.Send(command);
            
            if (result.IsFailure)
            {
                _logger.LogWarning("Validação OAuth do Google falhou: {Error}", result.Error);
                return BadRequest(new { message = result.Error });
            }

            _logger.LogInformation("Validação OAuth do Google realizada com sucesso");
            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar validação OAuth do Google");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Valida dados OAuth do Instagram (sem fazer login)
    /// Usado para verificar se o usuário existe e obter dados para preencher o cadastro
    /// </summary>
    [HttpPost("oauth/instagram/validate")]
    public async Task<ActionResult<object>> ValidateInstagramOAuth([FromBody] ValidateInstagramOAuthCommand command)
    {
        try
        {
            _logger.LogInformation("Recebida requisição de validação OAuth do Instagram");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState inválido para validação OAuth do Instagram");
                return BadRequest(ModelState);
            }

            var result = await _mediator.Send(command);
            
            if (result.IsFailure)
            {
                _logger.LogWarning("Validação OAuth do Instagram falhou: {Error}", result.Error);
                return BadRequest(new { message = result.Error });
            }

            _logger.LogInformation("Validação OAuth do Instagram realizada com sucesso");
            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar validação OAuth do Instagram");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Troca código de autorização do Instagram por access token
    /// </summary>
    [HttpPost("oauth/instagram/exchange")]
    public async Task<ActionResult<InstagramTokenResponse>> ExchangeInstagramCode([FromBody] ExchangeInstagramCodeCommand command)
    {
        try
        {
            _logger.LogInformation("Recebida requisição para trocar código do Instagram por token");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState inválido para troca de código do Instagram");
                return BadRequest(ModelState);
            }

            var result = await _mediator.Send(command);
            
            if (result.IsFailure)
            {
                _logger.LogWarning("Troca de código do Instagram falhou: {Error}", result.Error);
                return BadRequest(new { message = result.Error });
            }

            _logger.LogInformation("Troca de código do Instagram realizada com sucesso");
            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar troca de código do Instagram");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

}
