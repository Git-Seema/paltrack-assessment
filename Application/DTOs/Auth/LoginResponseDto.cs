namespace Application.DTOs.Auth;
public class LoginResponseDto
{
    public string Token { get; set; } = default!;
    public string Email { get; set; } = default!;
}
