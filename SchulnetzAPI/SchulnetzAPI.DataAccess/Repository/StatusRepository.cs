using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;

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
        return _db.Statuss.Find(id);
    }    

    /// <inheritdoc />

    public IEnumerable<Status> GetAllStatuss()
    {
        return _db.Statuss.ToList();
    }    

    /// <inheritdoc />

    public void AddStatus(Status newStatus)
    {
        _db.Statuss.Add(newStatus);
        _db.SaveChanges();
    }    

    /// <inheritdoc />

    public void UpdateStatus(Status updateStatus)
    {
        _db.Statuss.Update(updateStatus);
        _db.SaveChanges();
    }    

    /// <inheritdoc />

    public void DeleteStatus(Status removeStatus)
    {
        _db.Statuss.Remove(removeStatus);
        _db.SaveChanges();
    }
}
