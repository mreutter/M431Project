using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.Auth;

/// <summary>
/// public: Request um einen Invite-Code für eine Lehrperson zu erzeugen.
/// Dieser Endpoint sollte nur für VicePrincipal/Administration zugänglich sein.
/// </summary>
public class CreateTeacherInviteRequestDto
{
    [Required, EmailAddress, MaxLength(100)]
    public string Email { get; set; } = "";

    /// <summary>Optional: Ablaufzeit in Stunden.</summary>
    [Range(1, 168)]
    public int ExpiresInHours { get; set; } = 72;
}
