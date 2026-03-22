using Api.Domain.Entities;

namespace Api.Application.Security;

public interface IJwtTokenService
{
    string CreateToken(User user);
}