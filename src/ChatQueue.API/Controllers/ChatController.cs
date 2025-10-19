using ChatQueue.Application.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ChatQueue.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IMediator _mediator;

    public ChatController(IMediator mediator) => _mediator = mediator;

    [HttpPost("session")]
    public async Task<IActionResult> CreateSession([FromBody] CreateChatSessionCommand command)
    {
        var result = await _mediator.Send(command);
        return result.Success
            ? Ok(new { sessionId = result.SessionId, status = "OK" })
            : StatusCode(503, new { message = result.Message });
    }
}
