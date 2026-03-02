using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MultiTests_Application.Interfaces.Services;
using MultiTests_Domain.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MultiTests_Application.Services;

public class JwtService(IOptions<TokenOptions> tokenOptions) : IJwtService
{
    private readonly TokenOptions _tokenOptions = tokenOptions.Value;
    public string GenerateToken(Guid UserId, string Username)
    {
        var claims = new Claim[]
        {
            new Claim("id", UserId.ToString()),
            new Claim("username", Username),
        };

        var token = new JwtSecurityToken(
            issuer: _tokenOptions.Issuer,
            audience: _tokenOptions.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddSeconds(_tokenOptions.LifeTime),
            signingCredentials:new SigningCredentials(
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_tokenOptions.SecretKey)),SecurityAlgorithms.HmacSha256)
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
