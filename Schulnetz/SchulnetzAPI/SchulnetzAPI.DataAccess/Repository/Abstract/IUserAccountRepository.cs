using SchulnetzAPI.DataAccess.Model;

namespace SchulnetzAPI.DataAccess.Repository.Abstract;

/// <summary>
/// public: Repository-Interface für Login-/Auth-Accounts.
/// Wird vom AuthService verwendet.
/// </summary>
public interface IUserAccountRepository
{
    /// <summary>
    /// Liefert einen UserAccount anhand der Email (für Login).
    /// </summary>
    UserAccount? GetByEmail(string email);

    /// <summary>
    /// Prüft, ob bereits ein Account mit dieser Email existiert.
    /// </summary>
    bool ExistsByEmail(string email);

    /// <summary>
    /// Fügt einen neuen UserAccount hinzu (Registration).
    /// </summary>
    void Add(UserAccount userAccount);

    /// <summary>
    /// Speichert Änderungen in der Datenbank.
    /// </summary>
    void Save();
}
