using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SchulnetzAPI.Services.Service.Abstract;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SchulnetzAPI.Services.Service;

/// <summary>
/// public: JWT-Token Generator.
/// </summary>
public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _cfg;

    public JwtTokenService(IConfiguration cfg) => _cfg = cfg;

    /// <summary>
    /// public: Erstellt ein JWT Token mit Claims.
    /// WICHTIG:
    /// - sub ist UserAccount.Id (nicht TeacherId)
    /// - teacher_id / viceprincipal_id werden zusätzlich gesetzt (NEU)
    /// </summary>
    public string CreateToken(
        int userAccountId,
        string email,
        string role,
        int? teacherId = null,
        int? vicePrincipalId = null)
    {
        var issuer = _cfg["Jwt:Issuer"]!;
        var audience = _cfg["Jwt:Audience"]!;
        var key = _cfg["Jwt:Key"]!;

        var claims = new List<Claim>
        {
            // sub = UserAccountId
            new Claim(JwtRegisteredClaimNames.Sub, userAccountId.ToString()),

            // email (jwt.io zeigt das als "email")
            new Claim(JwtRegisteredClaimNames.Email, email),

            // role (bei dir wird das als Microsoft-URI claim gespeichert)
            new Claim(ClaimTypes.Role, role),
        };

        //  NEU: eindeutige IDs als Claims, damit Frontend sauber arbeiten kann
        if (teacherId.HasValue)
            claims.Add(new Claim("teacher_id", teacherId.Value.ToString()));

        if (vicePrincipalId.HasValue)
            claims.Add(new Claim("viceprincipal_id", vicePrincipalId.Value.ToString()));

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var creds = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
