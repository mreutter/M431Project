using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.Auth;

public class LoginRequestDto
{
    public string Email { get; set; }
    public string Password { get; set; }
}
