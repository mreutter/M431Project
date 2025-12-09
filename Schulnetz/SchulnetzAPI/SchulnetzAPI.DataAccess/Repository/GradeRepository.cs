using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository.Abstract;

namespace SchulnetzAPI.DataAccess.Repository;

public class GradeRepository : IGradeRepository
{
    private readonly DBContext _db;

    /// <summary>
    /// Sets the DbContext reference.
    /// </summary>
    /// <param name="db">The database context to be used for data operations.</param>
    public GradeRepository(DBContext db)
    {
        _db = db;
    }    

    /// <inheritdoc />
    public Grade? GetGradeById(int id)
    {
        return _db.Grades.Find(id);
    }    

    /// <inheritdoc />
    public IEnumerable<Grade> GetAllGrades()
    {
        return _db.Grades.ToList();
    }    

    /// <inheritdoc />
    public void AddGrade(Grade newGrade)
    {
        _db.Grades.Add(newGrade);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void UpdateGrade(Grade updateGrade)
    {
        _db.Grades.Update(updateGrade);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void DeleteGrade(Grade removeGrade)
    {
        _db.Grades.Remove(removeGrade);
        _db.SaveChanges();
    }
}
