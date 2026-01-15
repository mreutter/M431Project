namespace Schulnetz.Shared.DTO.Auth;

/// <summary>
/// public: Response liefert NUR den Klartext-Code zurück,
/// damit er der Lehrperson übergeben werden kann.
/// </summary>
public class CreateTeacherInviteResponseDto
{
    public string Email { get; set; } = "";
    public string InviteCode { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
}
