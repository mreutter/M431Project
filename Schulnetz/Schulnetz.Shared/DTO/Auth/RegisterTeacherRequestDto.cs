using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.Auth;

/// <summary>
/// public: Wird vom Client an die API gesendet, um ein Lehrer-Login zu erstellen.
/// Sicherheit: InviteCode verhindert "Fake-Lehrer".
/// </summary>
public class RegisterTeacherRequestDto
{
    [Required, MaxLength(50)] public string Firstname { get; set; } = "";
    [Required, MaxLength(50)] public string Lastname { get; set; } = "";
    [Required, EmailAddress, MaxLength(100)] public string Email { get; set; } = "";

    [Required, MaxLength(50)] public string InviteCode { get; set; } = "";

    [Required, MinLength(8), MaxLength(100)] public string Password { get; set; } = "";
}
