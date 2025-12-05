/*using SchulnetzAPI.DataAccess.Model;

namespace SchulnetzAPI.DataAccess.Repository;

public class AuthRepository : IAuthRepository
{
    private readonly DBContext _db;
    
    /// <summary>
    /// Sets the DbContext reference.
    /// </summary>
    /// <param name="db">The database context to be used for data operations.</param>
    public AuthRepository(DBContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public Person? GetPersonByEmail(string email)
    {
        return _db.implementTeacher / VicePrincipal either or.FirstOrDefault(u => u.Email == email); //use Find instead?
    }
}
*/