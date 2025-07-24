using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CoreService.Application.Common.Interfaces;
using CoreService.Domain.Enumerations;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace CoreService.Infrastructure.Services;

public class JwtTokenService : IJwtTokenService
{
    private const string BarbeiroIdClaimType = "barbeiroId";
    private const string UsuarioIdClaimType = "usuarioId";
    private const string PerfilCliamType = "perfil";
    private const string BusinessIdClaimType = "businessId";
    private readonly IConfiguration _configuration;

    public JwtTokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(string usuarioId, string nome, UserRules perfil, string businessId)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuarioId),
            new(ClaimTypes.Name, nome),
            new(ClaimTypes.Role, perfil.ToString()),
            new(PerfilCliamType, perfil.ToString()),
            new(BarbeiroIdClaimType, usuarioId),
            new(UsuarioIdClaimType, usuarioId),
            new(BusinessIdClaimType, businessId)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
