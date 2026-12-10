using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LaptopStore.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace LaptopStore.Api.Helpers;

/// <summary>
/// Hỗ trợ sinh chuỗi JWT Bearer Token chứa thông tin định danh và Role của người dùng.
/// </summary>
public class JwtTokenGenerator
{
    private readonly IConfiguration _configuration;

    public JwtTokenGenerator(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public (string Token, DateTime ExpiresAt) GenerateToken(User user)
    {
        var jwtSection = _configuration.GetSection("Jwt");
        var secretKey = jwtSection["Key"]
            ?? throw new InvalidOperationException("Chưa cấu hình Jwt:Key trong appsettings.json");
        var issuer = jwtSection["Issuer"] ?? "LaptopStore.Api";
        var audience = jwtSection["Audience"] ?? "LaptopStore.Client";
        var expiryHours = int.TryParse(jwtSection["ExpiryHours"], out var h) ? h : 24;

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddHours(expiryHours);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, user.Role),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var tokenDescriptor = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        var token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        return (token, expiresAt);
    }
}
