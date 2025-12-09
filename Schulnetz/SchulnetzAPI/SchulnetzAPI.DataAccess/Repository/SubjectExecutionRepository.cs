using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository.Abstract;

namespace SchulnetzAPI.DataAccess.Repository;

public class SubjectExecutionRepository : ISubjectExecutionRepository
{
    private readonly DBContext _db;

    /// <summary>
    /// Sets the DbContext reference.
    /// </summary>
    /// <param name="db">The database context to be used for data operations.</param>
    public SubjectExecutionRepository(DBContext db)
    {
        _db = db;
    }    

    /// <inheritdoc />
    public SubjectExecution? GetSubjectExecutionById(int id)
    {
        return _db.SubjectExecutions.Find(id);
    }    

    /// <inheritdoc />
    public IEnumerable<SubjectExecution> GetAllSubjectExecutions()
    {
        return _db.SubjectExecutions.ToList();
    }    

    /// <inheritdoc />
    public void AddSubjectExecution(SubjectExecution newSubjectExecution)
    {
        _db.SubjectExecutions.Add(newSubjectExecution);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void UpdateSubjectExecution(SubjectExecution updateSubjectExecution)
    {
        _db.SubjectExecutions.Update(updateSubjectExecution);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void DeleteSubjectExecution(SubjectExecution removeSubjectExecution)
    {
        _db.SubjectExecutions.Remove(removeSubjectExecution);
        _db.SaveChanges();
    }

    public IEnumerable<SubjectExecution> GetSubjectExecutionsByTeacherId(int id)
    {
        return _db.SubjectExecutions 
            .Where(t => t.TeacherId == id)  // filters courses
            .ToList();
    }
}
