using System.Security.Claims;
using Application.Link.Command.CreateLink;
using Application.Link.Command.DeleteLink;
using Application.Link.Query.GetOriginalLink;
using Application.Link.Query.GetUserLinkById;
using Application.Link.Query.GetUserLinks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Dtos.Links;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LinksController(
    IMediator mediator,
    IHttpContextAccessor httpContextAccessor
    ) : ControllerBase
{

    private readonly IMediator _mediator = mediator;
    private readonly IHttpContextAccessor _accessor = httpContextAccessor;
    
    [HttpPost] 
    public async Task<IActionResult> CreateLink([FromBody] CreateLinkDto dto)
    {
        string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();
        
        var command = new CreateLinkCommand
        {
            LinkUrl = dto.LinkUrl,
            UserId = userId
        };
        var result = await _mediator.Send(command);
        
        return StatusCode(result.StatusCode, result); 
    }
    
    [HttpGet("{shortCode}")] 
    [AllowAnonymous] 
    public async Task<IActionResult> RedirectToOriginal(string shortCode)
    {
        var query = new GetOriginalLinkQuery
        {
            ShortCode =  shortCode
        };
        var result = await _mediator.Send(query);
        
        return StatusCode(result.StatusCode, result); 
    }
    
    [HttpGet] 
    public async Task<IActionResult> GetMyLinks() 
    { 
        string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();

        var query = new GetUserLinksQuery
        {
            UserId = userId
        };
        var result = await _mediator.Send(query);
        
        return StatusCode(result.StatusCode, result); 
    }

    
    [HttpGet("{id:int}")] 
    public async Task<IActionResult> GetLinkById(int id) 
    {
        string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();
        
        var query = new GetUserLinkById
        {
            UserId = userId,
            LinkId = id
        };
        var result = await _mediator.Send(query);
        
        return StatusCode(result.StatusCode, result); 
    }
    
    [HttpDelete("{id:int}")] 
    public async Task<IActionResult> DeleteLink(int id) 
    {
        string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();
        
        var command = new DeleteLinkCommand
        {
            UserId = userId,
            LinkId = id
        };
        var result = await _mediator.Send(command);
        
        return StatusCode(result.StatusCode, result); 
    }
        
}
