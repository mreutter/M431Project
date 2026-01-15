using SchulnetzAPI.DataAccess.Model;

namespace SchulnetzAPI.DataAccess.Repository.Abstract;

/// <summary>
/// public: Repository-Interface für TeacherInvite.
/// Dient zur Verwaltung von Invite-Codes für sichere Teacher-Registrierung.
/// </summary>
public interface ITeacherInviteRepository
{
    /// <summary>
    /// Holt einen Invite anhand der Email (oder null wenn keiner existiert).
    /// </summary>
    TeacherInvite? GetByEmail(string email);

    /// <summary>
    /// Prüft, ob ein Invite für diese Email existiert.
    /// </summary>
    bool ExistsByEmail(string email);

    /// <summary>
    /// Fügt einen neuen Invite hinzu.
    /// </summary>
    void Add(TeacherInvite invite);

    /// <summary>
    /// Aktualisiert einen bestehenden Invite (z.B. neues CodeHash, UsedAt, ExpiresAt).
    /// </summary>
    void Update(TeacherInvite invite);

    /// <summary>
    /// Löscht einen Invite anhand der Email (optional, z.B. Admin Cleanup).
    /// </summary>
    bool DeleteByEmail(string email);

    /// <summary>
    /// Persistiert Änderungen in der Datenbank.
    /// </summary>
    void Save();
}
