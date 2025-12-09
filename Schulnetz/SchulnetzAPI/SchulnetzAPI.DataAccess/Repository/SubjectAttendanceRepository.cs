using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository.Abstract;

namespace SchulnetzAPI.DataAccess.Repository;

public class SubjectAttendanceRepository : ISubjectAttendanceRepository
{
    private readonly DBContext _db;

    /// <summary>
    /// Sets the DbContext reference.
    /// </summary>
    /// <param name="db">The database context to be used for data operations.</param>
    public SubjectAttendanceRepository(DBContext db)
    {
        _db = db;
    }    

    /// <inheritdoc />
    public SubjectAttendance? GetSubjectAttendanceById(int id)
    {
        return _db.SubjectAttendances.Find(id);
    }    

    /// <inheritdoc />
    public IEnumerable<SubjectAttendance> GetAllSubjectAttendances()
    {
        return _db.SubjectAttendances.ToList();
    }    

    /// <inheritdoc />
    public void AddSubjectAttendance(SubjectAttendance newSubjectAttendance)
    {
        _db.SubjectAttendances.Add(newSubjectAttendance);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void UpdateSubjectAttendance(SubjectAttendance updateSubjectAttendance)
    {
        _db.SubjectAttendances.Update(updateSubjectAttendance);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void DeleteSubjectAttendance(SubjectAttendance removeSubjectAttendance)
    {
        _db.SubjectAttendances.Remove(removeSubjectAttendance);
        _db.SaveChanges();
    }
}
