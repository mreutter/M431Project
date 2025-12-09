using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository.Abstract;

namespace SchulnetzAPI.DataAccess.Repository;

public class SubjectRepository : ISubjectRepository
{
    private readonly DBContext _db;

    /// <summary>
    /// Sets the DbContext reference.
    /// </summary>
    /// <param name="db">The database context to be used for data operations.</param>
    public SubjectRepository(DBContext db)
    {
        _db = db;
    }    

    /// <inheritdoc />
    public Subject? GetSubjectById(int id)
    {
        return _db.Subjects.Find(id);
    }    

    /// <inheritdoc />
    public IEnumerable<Subject> GetAllSubjects()
    {
        return _db.Subjects.ToList();
    }    

    /// <inheritdoc />
    public void AddSubject(Subject newSubject)
    {
        _db.Subjects.Add(newSubject);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void UpdateSubject(Subject updateSubject)
    {
        _db.Subjects.Update(updateSubject);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void DeleteSubject(Subject removeSubject)
    {
        _db.Subjects.Remove(removeSubject);
        _db.SaveChanges();
    }
}
