using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository.Abstract;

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
        return _db.SchoolClasses.Find(id);
    }    

    /// <inheritdoc />
    public IEnumerable<SchoolClass> GetAllSchoolClasss()
    {
        return _db.SchoolClasses.ToList();
    }    

    /// <inheritdoc />
    public void AddSchoolClass(SchoolClass newSchoolClass)
    {
        _db.SchoolClasses.Add(newSchoolClass);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void UpdateSchoolClass(SchoolClass updateSchoolClass)
    {
        _db.SchoolClasses.Update(updateSchoolClass);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void DeleteSchoolClass(SchoolClass removeSchoolClass)
    {
        _db.SchoolClasses.Remove(removeSchoolClass);
        _db.SaveChanges();
    }
}
