using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository;
using SchulnetzAPI.Services.DTO;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SchulnetzAPI.Services.Service;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IConfiguration _config;

    public AuthService(IAuthRepository authRepository, IConfiguration config)
    {
        _authRepository = authRepository;
        _config = config;
    }

    public LoginResponseDto? VerifyUsername(LoginRequestDto loginReq)
    {
        Person? person = _authRepository.GetPersonByUsername(loginReq.Username);
        if (person == null) return null;

        return new LoginResponseDto { Token = GenerateJwtToken(person) };
    }

    private string GenerateJwtToken(Person person)
    {
        JwtSecurityTokenHandler tokenHandler = new();

        byte[] key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);

        Claim[] claims = new[]
        {
            //Claims
            new Claim(JwtRegisteredClaimNames.Sub, person.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, person.Email),
            new Claim(JwtRegisteredClaimNames.GivenName, person.FirstName),
            new Claim(JwtRegisteredClaimNames.FamilyName, person.LastName)// Claims ----------------------------------------------- From config
        };

        SecurityTokenDescriptor tokenDescriptor = new
            SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(2), // Expiry time
            Issuer = _config["Jwt:Issuer"],
            Audience = _config["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature // Hashing algorithm
            )
        };

        SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
