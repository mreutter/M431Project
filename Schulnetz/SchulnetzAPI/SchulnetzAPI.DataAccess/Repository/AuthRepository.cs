using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository.Abstract;

namespace SchulnetzAPI.DataAccess.Repository;

/// <summary>
/// public: EF Core Implementierung für IAuthRepository.
/// Enthält alle DB-Zugriffe für Login/Registrierung/Invite.
/// </summary>
public class AuthRepository : IAuthRepository
{
    private readonly DBContext _context;

    /// <summary>
    /// public: DBContext via Dependency Injection.
    /// </summary>
    public AuthRepository(DBContext context)
    {
        _context = context;
    }

    // =========================
    // Lookups
    // =========================

    /// <inheritdoc />
    public Teacher? GetTeacherByEmail(string email)
    {
        email = (email ?? string.Empty).Trim();

        return _context.Teachers
            .AsNoTracking()
            .FirstOrDefault(t => t.Email == email);
    }

    /// <inheritdoc />
    public VicePrincipal? GetVicePrincipalByEmail(string email)
    {
        email = (email ?? string.Empty).Trim();

        return _context.VicePrincipals
            .AsNoTracking()
            .FirstOrDefault(vp => vp.Email == email);
    }

    /// <inheritdoc />
    public UserAccount? GetUserAccountByEmail(string email)
    {
        email = (email ?? string.Empty).Trim();

        return _context.UserAccounts
            .FirstOrDefault(u => u.Email == email);
        // Hinweis: absichtlich ohne AsNoTracking, falls der Service später den Account updaten will
    }

    /// <inheritdoc />
    public bool UserAccountExists(string email)
    {
        email = (email ?? string.Empty).Trim();
        return _context.UserAccounts.Any(u => u.Email == email);
    }

    // =========================
    // UserAccount
    // =========================

    /// <inheritdoc />
    public void AddUserAccount(UserAccount account)
    {
        // kleine Safety: Email trimmen
        account.Email = (account.Email ?? string.Empty).Trim();
        _context.UserAccounts.Add(account);
    }

    // =========================
    // Invite Handling
    // =========================

    /// <inheritdoc />
    public TeacherInvite? GetTeacherInviteByEmail(string email)
    {
        email = (email ?? string.Empty).Trim();

        return _context.TeacherInvites
            .FirstOrDefault(i => i.Email == email);
    }

    /// <inheritdoc />
    public void UpsertTeacherInvite(TeacherInvite invite)
    {
        invite.Email = (invite.Email ?? string.Empty).Trim();

        // Existiert bereits ein Invite für diese Email?
        var existing = _context.TeacherInvites.FirstOrDefault(i => i.Email == invite.Email);

        if (existing == null)
        {
            _context.TeacherInvites.Add(invite);
            return;
        }

        // Update: Nur die relevanten Felder überschreiben
        existing.CodeHash = invite.CodeHash;
        existing.ExpiresAt = invite.ExpiresAt;
        existing.UsedAt = invite.UsedAt;
       

        _context.TeacherInvites.Update(existing);
    }

    /// <inheritdoc />
    public void MarkInviteUsed(TeacherInvite invite)
    {
        // Wenn Invite tracked ist, genügt Feld setzen.
        // Wenn nicht tracked, attachen wir es.
        if (_context.Entry(invite).State == EntityState.Detached)
        {
            _context.TeacherInvites.Attach(invite);
        }

        invite.UsedAt = DateTime.UtcNow;
        _context.TeacherInvites.Update(invite);
    }

    // =========================
    // Save
    // =========================

    /// <inheritdoc />
    public void Save()
    {
        _context.SaveChanges();
    }
}
