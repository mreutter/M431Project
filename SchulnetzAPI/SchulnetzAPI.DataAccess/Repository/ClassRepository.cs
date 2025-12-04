using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;

namespace SchulnetzAPI.DataAccess.Repository;

public class ClassRepository : IClassRepository
{
    private readonly DBContext _db;

    /// <summary>
    /// Sets the DbContext reference.
    /// </summary>
    /// <param name="db">The database context to be used for data operations.</param>
    public ClassRepository(DBContext db)
    {
        _db = db;
    }    

    /// <inheritdoc />

    public Class? GetClassById(int id)
    {
        return _db.Classs.Find(id);
    }    

    /// <inheritdoc />

    public IEnumerable<Class> GetAllClasss()
    {
        return _db.Classs.ToList();
    }    

    /// <inheritdoc />

    public void AddClass(Class newClass)
    {
        _db.Classs.Add(newClass);
        _db.SaveChanges();
    }    

    /// <inheritdoc />

    public void UpdateClass(Class updateClass)
    {
        _db.Classs.Update(updateClass);
        _db.SaveChanges();
    }    

    /// <inheritdoc />

    public void DeleteClass(Class removeClass)
    {
        _db.Classs.Remove(removeClass);
        _db.SaveChanges();
    }
}
