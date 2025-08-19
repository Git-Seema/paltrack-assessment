using Application.Abstractions;
using Application.Abstractions.Repositories;
using Application.DTOs.Auth;
using Application.Services;
using Domain.Entities;
using Moq;
using Xunit;

public class AuthServiceTests
{
    [Fact]
    public async Task LoginAsync_ReturnsToken_WhenValid()
    {
        var user = new User { Email = "demo@demo.com", PasswordHash = [1], PasswordSalt = [2] };

        var users = new Mock<IUserRepository>();
        users.Setup(r => r.FindByEmailAsync("demo@demo.com", default)).ReturnsAsync(user);
        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.Verify("Demo@123", user.PasswordHash, user.PasswordSalt)).Returns(true);
        var jwt = new Mock<IJwtTokenService>();
        jwt.Setup(j => j.GenerateToken(user)).Returns("token123");

        var sut = new AuthService(users.Object, hasher.Object, jwt.Object);
        var res = await sut.LoginAsync(new LoginRequestDto { Email = "demo@demo.com", Password = "Demo@123" });

        Assert.Equal("token123", res.Token);
    }
}
