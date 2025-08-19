using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Abstractions;
using Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Security;
// JwtTokenService is responsible for generating JWT tokens for users
public class JwtTokenService(IConfiguration config) : IJwtTokenService
{
    // GenerateToken creates a JWT token for the given user
    public string GenerateToken(User user)
    {
        // Retrieve the security key from configuration and create a symmetric security key
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));

        // Create signing credentials using the security key and HMAC SHA256 algorithm
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Define the claims to be included in the token
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email) 
        };

        // Create the JWT token with specified claims, expiration time, and signing credentials
        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1), // Token expires in 8 hours
            signingCredentials: creds);

        // Return the serialized token as a string
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
