using Application.Abstractions;
using Application.Abstractions.Repositories;
using Application.DTOs.Auth;

namespace Application.Services;

public class AuthService(IUserRepository users, IPasswordHasher hasher, IJwtTokenService jwt) : IAuthService
{
    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto req, CancellationToken ct = default)
    {
        var user = await users.FindByEmailAsync(req.Email, ct)
                   ?? throw new UnauthorizedAccessException("Invalid credentials");
        if (!hasher.Verify(req.Password, user.PasswordHash, user.PasswordSalt))
            throw new UnauthorizedAccessException("Invalid credentials");

        return new LoginResponseDto { Email = user.Email, Token = jwt.GenerateToken(user) };
    }
}
