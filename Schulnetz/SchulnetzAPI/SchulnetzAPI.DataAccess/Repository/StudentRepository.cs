using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository.Abstract;

namespace SchulnetzAPI.DataAccess.Repository;

public class StudentRepository : IStudentRepository
{
    private readonly DBContext _db;

    /// <summary>
    /// Sets the DbContext reference.
    /// </summary>
    /// <param name="db">The database context to be used for data operations.</param>
    public StudentRepository(DBContext db)
    {
        _db = db;
    }    

    /// <inheritdoc />
    public Student? GetStudentById(int id)
    {
        return _db.Students.Find(id);
    }    

    /// <inheritdoc />
    public IEnumerable<Student> GetAllStudents()
    {
        return _db.Students.ToList();
    }    

    /// <inheritdoc />
    public void AddStudent(Student newStudent)
    {
        _db.Students.Add(newStudent);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void UpdateStudent(Student updateStudent)
    {
        _db.Students.Update(updateStudent);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void DeleteStudent(Student removeStudent)
    {
        _db.Students.Remove(removeStudent);
        _db.SaveChanges();
    }
}
