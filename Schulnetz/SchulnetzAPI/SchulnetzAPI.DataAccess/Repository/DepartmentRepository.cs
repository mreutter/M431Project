using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository.Abstract;

namespace SchulnetzAPI.DataAccess.Repository;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly DBContext _db;

    /// <summary>
    /// Sets the DbContext reference.
    /// </summary>
    /// <param name="db">The database context to be used for data operations.</param>
    public DepartmentRepository(DBContext db)
    {
        _db = db;
    }    

    /// <inheritdoc />
    public Department? GetDepartmentById(int id)
    {
        return _db.Departments.Find(id);
    }    

    /// <inheritdoc />
    public IEnumerable<Department> GetAllDepartments()
    {
        return _db.Departments.ToList();
    }    

    /// <inheritdoc />
    public void AddDepartment(Department newDepartment)
    {
        _db.Departments.Add(newDepartment);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void UpdateDepartment(Department updateDepartment)
    {
        _db.Departments.Update(updateDepartment);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void DeleteDepartment(Department removeDepartment)
    {
        _db.Departments.Remove(removeDepartment);
        _db.SaveChanges();
    }
}
