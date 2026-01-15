using SchulnetzAPI.DataAccess.Model;

namespace SchulnetzAPI.DataAccess.Repository.Abstract;

/// <summary>
/// public: Repository für Authentifizierungs-bezogene DB-Zugriffe.
/// Kapselt Abfragen rund um Login/Registrierung (Teacher/VicePrincipal/UserAccount/Invite).
/// </summary>
public interface IAuthRepository
{
    // =========================
    // Lookups (für Login / Registrierung)
    // =========================

    /// <summary>Teacher anhand Email (Stammdatenprüfung bei Registrierung).</summary>
    Teacher? GetTeacherByEmail(string email);

    /// <summary>VicePrincipal anhand Email (Login/Role-Zuordnung).</summary>
    VicePrincipal? GetVicePrincipalByEmail(string email);

    /// <summary>UserAccount anhand Email (Login: PasswordHash prüfen).</summary>
    UserAccount? GetUserAccountByEmail(string email);

    /// <summary>Prüft, ob UserAccount für Email bereits existiert.</summary>
    bool UserAccountExists(string email);

    // =========================
    // UserAccount (Registration)
    // =========================

    /// <summary>Neuen UserAccount hinzufügen (z.B. Teacher Registrieren).</summary>
    void AddUserAccount(UserAccount account);

    // =========================
    // Invite Handling (Teacher Registration)
    // =========================

    /// <summary>Invite anhand Email (oder null wenn keiner existiert).</summary>
    TeacherInvite? GetTeacherInviteByEmail(string email);

    /// <summary>
    /// Invite upserten: wenn existiert -> aktualisieren, sonst neu hinzufügen.
    /// </summary>
    void UpsertTeacherInvite(TeacherInvite invite);

    /// <summary>Invite als benutzt markieren.</summary>
    void MarkInviteUsed(TeacherInvite invite);

    // =========================
    // Persistieren
    // =========================
    void Save();
}
