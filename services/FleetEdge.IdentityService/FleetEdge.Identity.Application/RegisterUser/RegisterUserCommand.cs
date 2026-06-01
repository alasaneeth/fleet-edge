using FleetEdge.Identity.Application.DTOs;
using MediatR;

namespace FleetEdge.Identity.Application.Features.Commands.RegisterUser;

public class RegisterUserCommand : IRequest<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public int Role { get; set; }
}