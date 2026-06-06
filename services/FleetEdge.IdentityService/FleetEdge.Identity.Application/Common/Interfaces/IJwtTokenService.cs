using FleetEdge.Identity.Domain.Entities;

namespace FleetEdge.Identity.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
}