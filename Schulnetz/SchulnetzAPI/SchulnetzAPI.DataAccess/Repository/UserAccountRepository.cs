using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository.Abstract;
using Microsoft.EntityFrameworkCore;

namespace SchulnetzAPI.DataAccess.Repository;

/// <summary>
/// public: Konkrete Repository-Implementierung für UserAccount.
/// Kapselt den Zugriff auf die Tabelle useraccount.
/// </summary>
public class UserAccountRepository : IUserAccountRepository
{
    private readonly DBContext _context;

    /// <summary>
    /// public: DBContext wird via Dependency Injection übergeben.
    /// </summary>
    public UserAccountRepository(DBContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public UserAccount? GetByEmail(string email)
    {
        return _context.UserAccounts
            .AsNoTracking()
            .FirstOrDefault(u => u.Email == email);
    }

    /// <inheritdoc />
    public bool ExistsByEmail(string email)
    {
        return _context.UserAccounts.Any(u => u.Email == email);
    }

    /// <inheritdoc />
    public void Add(UserAccount userAccount)
    {
        _context.UserAccounts.Add(userAccount);
    }

    /// <inheritdoc />
    public void Save()
    {
        _context.SaveChanges();
    }
}
