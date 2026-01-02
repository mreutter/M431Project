using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository.Abstract;

namespace SchulnetzAPI.DataAccess.Repository;

/// <summary>
/// public: EF Core Implementierung für TeacherInvite.
/// Kapselt Zugriff auf Tabelle "teacher_invite".
/// </summary>
public class TeacherInviteRepository : ITeacherInviteRepository
{
    private readonly DBContext _context;

    /// <summary>
    /// public: DBContext wird via Dependency Injection bereitgestellt.
    /// </summary>
    public TeacherInviteRepository(DBContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public TeacherInvite? GetByEmail(string email)
    {
        email = email.Trim();

        // AsNoTracking: schneller für Read-only (wir können später Update separat machen)
        return _context.TeacherInvites
            .AsNoTracking()
            .FirstOrDefault(i => i.Email == email);
    }

    /// <inheritdoc />
    public bool ExistsByEmail(string email)
    {
        email = email.Trim();
        return _context.TeacherInvites.Any(i => i.Email == email);
    }

    /// <inheritdoc />
    public void Add(TeacherInvite invite)
    {
        // Basis-Schutz: Email trimmen
        invite.Email = invite.Email.Trim();
        _context.TeacherInvites.Add(invite);
    }

    /// <inheritdoc />
    public void Update(TeacherInvite invite)
    {
        // Wichtig: Wenn wir AsNoTracking geladen haben,
        // müssen wir Entity "attachen" bzw. Update verwenden.
        invite.Email = invite.Email.Trim();
        _context.TeacherInvites.Update(invite);
    }

    /// <inheritdoc />
    public bool DeleteByEmail(string email)
    {
        email = email.Trim();
        var existing = _context.TeacherInvites.FirstOrDefault(i => i.Email == email);
        if (existing == null) return false;

        _context.TeacherInvites.Remove(existing);
        return true;
    }

    /// <inheritdoc />
    public void Save()
    {
        _context.SaveChanges();
    }
}
