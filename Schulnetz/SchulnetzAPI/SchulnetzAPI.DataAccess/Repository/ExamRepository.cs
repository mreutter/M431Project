using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository.Abstract;

namespace SchulnetzAPI.DataAccess.Repository;

public class ExamRepository : IExamRepository
{
    private readonly DBContext _db;

    /// <summary>
    /// Sets the DbContext reference.
    /// </summary>
    /// <param name="db">The database context to be used for data operations.</param>
    public ExamRepository(DBContext db)
    {
        _db = db;
    }    

    /// <inheritdoc />
    public Exam? GetExamById(int id)
    {
        return _db.Exams.Find(id);
    }    

    /// <inheritdoc />
    public IEnumerable<Exam> GetAllExams()
    {
        return _db.Exams.ToList();
    }    

    /// <inheritdoc />
    public void AddExam(Exam newExam)
    {
        _db.Exams.Add(newExam);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void UpdateExam(Exam updateExam)
    {
        _db.Exams.Update(updateExam);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void DeleteExam(Exam removeExam)
    {
        _db.Exams.Remove(removeExam);
        _db.SaveChanges();
    }
}
