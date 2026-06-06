using FleetEdge.Identity.Application.DTOs;
using MediatR;

namespace FleetEdge.Identity.Application.Features.Commands.LoginUser;

public class LoginUserCommand : IRequest<LoginResponse>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}