using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository.Abstract;

namespace SchulnetzAPI.DataAccess.Repository;

public class TeacherRepository : ITeacherRepository
{
    private readonly DBContext _db;

    /// <summary>
    /// Sets the DbContext reference.
    /// </summary>
    /// <param name="db">The database context to be used for data operations.</param>
    public TeacherRepository(DBContext db)
    {
        _db = db;
    }    

    /// <inheritdoc />
    public Teacher? GetTeacherById(int id)
    {
        return _db.Teachers.Find(id);
    }    

    /// <inheritdoc />
    public IEnumerable<Teacher> GetAllTeachers()
    {
        return _db.Teachers.ToList();
    }    

    /// <inheritdoc />
    public void AddTeacher(Teacher newTeacher)
    {
        _db.Teachers.Add(newTeacher);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void UpdateTeacher(Teacher updateTeacher)
    {
        _db.Teachers.Update(updateTeacher);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void DeleteTeacher(Teacher removeTeacher)
    {
        _db.Teachers.Remove(removeTeacher);
        _db.SaveChanges();

    }



    public Teacher? GetByEmail(string email)
    {
        email = email.Trim();

        return _db.Teachers
            .AsNoTracking()
            .FirstOrDefault(t => t.Email == email);
    }

    public void Save()
    {
        _db.SaveChanges();
    }

}
