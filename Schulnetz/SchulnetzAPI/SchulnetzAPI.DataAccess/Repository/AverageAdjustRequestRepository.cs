using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository.Abstract;

namespace SchulnetzAPI.DataAccess.Repository;

public class AverageAdjustRequestRepository : IAverageAdjustRequestRepository
{
    private readonly DBContext _db;

    /// <summary>
    /// Sets the DbContext reference.
    /// </summary>
    /// <param name="db">The database context to be used for data operations.</param>
    public AverageAdjustRequestRepository(DBContext db)
    {
        _db = db;
    }    

    /// <inheritdoc />
    public AverageAdjustRequest? GetAverageAdjustRequestById(int id)
    {
        return _db.AverageAdjustRequests.Find(id);
    }    

    /// <inheritdoc />
    public IEnumerable<AverageAdjustRequest> GetAllAverageAdjustRequests()
    {
        return _db.AverageAdjustRequests.ToList();
    }    

    /// <inheritdoc />
    public void AddAverageAdjustRequest(AverageAdjustRequest newAverageAdjustRequest)
    {
        _db.AverageAdjustRequests.Add(newAverageAdjustRequest);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void UpdateAverageAdjustRequest(AverageAdjustRequest updateAverageAdjustRequest)
    {
        _db.AverageAdjustRequests.Update(updateAverageAdjustRequest);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void DeleteAverageAdjustRequest(AverageAdjustRequest removeAverageAdjustRequest)
    {
        _db.AverageAdjustRequests.Remove(removeAverageAdjustRequest);
        _db.SaveChanges();
    }
}
