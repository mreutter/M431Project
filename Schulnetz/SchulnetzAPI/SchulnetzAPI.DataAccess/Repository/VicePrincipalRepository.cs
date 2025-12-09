using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository.Abstract;

namespace SchulnetzAPI.DataAccess.Repository;

public class VicePrincipalRepository : IVicePrincipalRepository
{
    private readonly DBContext _db;

    /// <summary>
    /// Sets the DbContext reference.
    /// </summary>
    /// <param name="db">The database context to be used for data operations.</param>
    public VicePrincipalRepository(DBContext db)
    {
        _db = db;
    }    

    /// <inheritdoc />
    public VicePrincipal? GetVicePrincipalById(int id)
    {
        return _db.VicePrincipals.Find(id);
    }    

    /// <inheritdoc />
    public IEnumerable<VicePrincipal> GetAllVicePrincipals()
    {
        return _db.VicePrincipals.ToList();
    }    

    /// <inheritdoc />
    public void AddVicePrincipal(VicePrincipal newVicePrincipal)
    {
        _db.VicePrincipals.Add(newVicePrincipal);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void UpdateVicePrincipal(VicePrincipal updateVicePrincipal)
    {
        _db.VicePrincipals.Update(updateVicePrincipal);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void DeleteVicePrincipal(VicePrincipal removeVicePrincipal)
    {
        _db.VicePrincipals.Remove(removeVicePrincipal);
        _db.SaveChanges();
    }
}
