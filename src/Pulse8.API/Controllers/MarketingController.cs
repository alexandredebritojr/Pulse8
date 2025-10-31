using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pulse8.Application.Marketing.Commands.CreateAsset;
using Pulse8.Application.Marketing.Commands.UpdateAsset;
using Pulse8.Application.Marketing.Commands.DeleteAsset;
using Pulse8.Application.Marketing.Queries.GetAssets;
using Pulse8.Application.Marketing.Queries.GetMarketingCampaigns;
using Pulse8.Application.Marketing.Queries.GetMarketingCampaignById;
using Pulse8.Application.Marketing.Commands.CreateMarketingCampaign;
using Pulse8.Application.Marketing.Commands.UpdateMarketingCampaign;
using Pulse8.Application.Marketing.Commands.DeleteMarketingCampaign;
using Pulse8.Application.Marketing.Commands.CreateMarketingPost;
using Pulse8.Application.Marketing.Commands.UpdateMarketingPost;
using Pulse8.Application.Marketing.Commands.DeleteMarketingPost;
using Pulse8.Application.Marketing.Queries.GetMarketingPosts;
using Pulse8.Application.Marketing.Queries.GetMarketingPostById;
using Pulse8.Application.Marketing.Queries.GetAssetById;

namespace Pulse8.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MarketingController : ControllerBase
{
    private readonly IMediator _mediator;

    public MarketingController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtém lista de campanhas de marketing com paginação e filtros
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<GetMarketingCampaignsResponse>> GetMarketingCampaigns([FromQuery] GetMarketingCampaignsQuery query)
    {
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém uma campanha de marketing por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<GetMarketingCampaignByIdResponse>> GetMarketingCampaignById(Guid id)
    {
        var query = new GetMarketingCampaignByIdQuery { Id = id };
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém lista de ativos de marketing com paginação e filtros
    /// </summary>
    [HttpGet("assets")]
    public async Task<ActionResult<GetAssetsResponse>> GetAssets([FromQuery] GetAssetsQuery query)
    {
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém um ativo de marketing por ID
    /// </summary>
    [HttpGet("assets/{id}")]
    public async Task<ActionResult<GetAssetByIdResponse>> GetAssetById(Guid id)
    {
        var query = new GetAssetByIdQuery { Id = id };
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }


    /// <summary>
    /// Cria uma nova campanha de marketing
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateMarketingCampaign(CreateMarketingCampaignCommand command)
    {
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(GetMarketingCampaigns), new { id = result.Value }, result.Value);
    }

    /// <summary>
    /// Atualiza uma campanha de marketing existente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Guid>> UpdateMarketingCampaign(Guid id, UpdateMarketingCampaignCommand command)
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
    /// Exclui uma campanha de marketing
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<Guid>> DeleteMarketingCampaign(Guid id)
    {
        var command = new DeleteMarketingCampaignCommand { Id = id };
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Cria um novo ativo de marketing
    /// </summary>
    [HttpPost("assets")]
    public async Task<ActionResult<Guid>> CreateAsset(CreateAssetCommand command)
    {
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(GetAssets), new { id = result.Value }, result.Value);
    }

    /// <summary>
    /// Atualiza um ativo de marketing existente
    /// </summary>
    [HttpPut("assets/{id}")]
    public async Task<ActionResult<Guid>> UpdateAsset(Guid id, UpdateAssetCommand command)
    {
        // Definir o ID do comando com o ID da URL
        command = command with { Id = id };

        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Exclui um ativo de marketing
    /// </summary>
    [HttpDelete("assets/{id}")]
    public async Task<ActionResult<Guid>> DeleteAsset(Guid id)
    {
        var command = new DeleteAssetCommand { Id = id };
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém lista de posts de marketing com paginação e filtros
    /// </summary>
    [HttpGet("posts")]
    public async Task<ActionResult<GetMarketingPostsResponse>> GetMarketingPosts([FromQuery] GetMarketingPostsQuery query)
    {
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém um post de marketing por ID
    /// </summary>
    [HttpGet("posts/{id}")]
    public async Task<ActionResult<MarketingPostDto>> GetMarketingPostById(Guid id)
    {
        var query = new GetMarketingPostByIdQuery { Id = id };
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Cria um novo post de marketing
    /// </summary>
    [HttpPost("posts")]
    public async Task<ActionResult<Guid>> CreateMarketingPost(CreateMarketingPostCommand command)
    {
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(GetMarketingPosts), new { id = result.Value }, result.Value);
    }

    /// <summary>
    /// Atualiza um post de marketing existente
    /// </summary>
    [HttpPut("posts/{id}")]
    public async Task<ActionResult<Guid>> UpdateMarketingPost(Guid id, UpdateMarketingPostCommand command)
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
    /// Exclui um post de marketing
    /// </summary>
    [HttpDelete("posts/{id}")]
    public async Task<ActionResult<Guid>> DeleteMarketingPost(Guid id)
    {
        var command = new DeleteMarketingPostCommand { Id = id };
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }
}
