using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;

namespace SchulnetzAPI.DataAccess.Repository;

public class SchoolClassRepository : ISchoolClassRepository
{
    private readonly DBContext _db;

    /// <summary>
    /// Sets the DbContext reference.
    /// </summary>
    /// <param name="db">The database context to be used for data operations.</param>
    public SchoolClassRepository(DBContext db)
    {
        _db = db;
    }    

    /// <inheritdoc />

    public SchoolClass? GetSchoolClassById(int id)
    {
        return _db.SchoolClasss.Find(id);
    }    

    /// <inheritdoc />

    public IEnumerable<SchoolClass> GetAllSchoolClasss()
    {
        return _db.SchoolClasss.ToList();
    }    

    /// <inheritdoc />

    public void AddSchoolClass(SchoolClass newSchoolClass)
    {
        _db.SchoolClasss.Add(newSchoolClass);
        _db.SaveChanges();
    }    

    /// <inheritdoc />

    public void UpdateSchoolClass(SchoolClass updateSchoolClass)
    {
        _db.SchoolClasss.Update(updateSchoolClass);
        _db.SaveChanges();
    }    

    /// <inheritdoc />

    public void DeleteSchoolClass(SchoolClass removeSchoolClass)
    {
        _db.SchoolClasss.Remove(removeSchoolClass);
        _db.SaveChanges();
    }
}
