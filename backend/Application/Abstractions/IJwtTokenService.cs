using Domain.Entities;
namespace Application.Abstractions;
public interface IJwtTokenService
{
    string GenerateToken(User user);
}
