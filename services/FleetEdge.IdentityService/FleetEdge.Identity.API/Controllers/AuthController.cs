using FleetEdge.Identity.Application.Features.Commands.LoginUser;
using FleetEdge.Identity.Application.Features.Commands.RegisterUser;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FleetEdge.Identity.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterUserCommand command)
    {
        var userId = await _mediator.Send(command);
        return Ok(new
        {
            UserId = userId,
            Message = "User registered successfully."
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginUserCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }
}