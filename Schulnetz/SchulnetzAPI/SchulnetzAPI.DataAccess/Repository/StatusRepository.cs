using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository.Abstract;

namespace SchulnetzAPI.DataAccess.Repository;

public class StatusRepository : IStatusRepository
{
    private readonly DBContext _db;

    /// <summary>
    /// Sets the DbContext reference.
    /// </summary>
    /// <param name="db">The database context to be used for data operations.</param>
    public StatusRepository(DBContext db)
    {
        _db = db;
    }    

    /// <inheritdoc />
    public Status? GetStatusById(int id)
    {
        return _db.Statuses.Find(id);
    }    

    /// <inheritdoc />
    public IEnumerable<Status> GetAllStatuss()
    {
        return _db.Statuses.ToList();
    }    

    /// <inheritdoc />
    public void AddStatus(Status newStatus)
    {
        _db.Statuses.Add(newStatus);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void UpdateStatus(Status updateStatus)
    {
        _db.Statuses.Update(updateStatus);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void DeleteStatus(Status removeStatus)
    {
        _db.Statuses.Remove(removeStatus);
        _db.SaveChanges();
    }
}
