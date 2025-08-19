using Application.DTOs.Auth;
namespace Application.Services;
public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto req, CancellationToken ct = default);
}
