using Schulnetz.Shared.DTO.Auth;

namespace SchulnetzAPI.Services.Service.Abstract;

/// <summary>
/// public: Authentifizierungs- und Registrierungslogik.
/// - Login (JWT Token erstellen)
/// - Teacher-Registration via Invite-Code
/// - Invite-Code Erstellung (nur Prorektor)
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// public: Prüft Email/Password und gibt bei Erfolg ein JWT Token zurück.
    /// </summary>
    LoginResponseDto? VerifyCredentials(LoginRequestDto loginReq);

    /// <summary>
    /// public: Registriert einen Teacher sicher mittels:
    /// - Email existiert in Teacher-Tabelle
    /// - Vorname/Nachname matcht (gegen DB)
    /// - Invite-Code existiert, ist gültig, nicht benutzt, nicht abgelaufen
    /// - erstellt UserAccount mit gehashtem Passwort
    /// </summary>
    bool RegisterTeacher(RegisterTeacherRequestDto dto);

    /// <summary>
    /// public: Erstellt/erneuert einen Invite-Code für einen Teacher.
    /// - Teacher muss in Teacher-Tabelle existieren
    /// - Code wird gehasht gespeichert, Klartext nur als Response zurückgegeben
    /// </summary>
    CreateTeacherInviteResponseDto? CreateTeacherInvite(CreateTeacherInviteRequestDto dto);
}
