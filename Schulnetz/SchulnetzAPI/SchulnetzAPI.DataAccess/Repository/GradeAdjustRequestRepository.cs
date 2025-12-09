using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository.Abstract;

namespace SchulnetzAPI.DataAccess.Repository;

public class GradeAdjustRequestRepository : IGradeAdjustRequestRepository
{
    private readonly DBContext _db;

    /// <summary>
    /// Sets the DbContext reference.
    /// </summary>
    /// <param name="db">The database context to be used for data operations.</param>
    public GradeAdjustRequestRepository(DBContext db)
    {
        _db = db;
    }    

    /// <inheritdoc />
    public GradeAdjustRequest? GetGradeAdjustRequestById(int id)
    {
        return _db.GradeAdjustRequests.Find(id);
    }    

    /// <inheritdoc />
    public IEnumerable<GradeAdjustRequest> GetAllGradeAdjustRequests()
    {
        return _db.GradeAdjustRequests.ToList();
    }    

    /// <inheritdoc />
    public void AddGradeAdjustRequest(GradeAdjustRequest newGradeAdjustRequest)
    {
        _db.GradeAdjustRequests.Add(newGradeAdjustRequest);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void UpdateGradeAdjustRequest(GradeAdjustRequest updateGradeAdjustRequest)
    {
        _db.GradeAdjustRequests.Update(updateGradeAdjustRequest);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void DeleteGradeAdjustRequest(GradeAdjustRequest removeGradeAdjustRequest)
    {
        _db.GradeAdjustRequests.Remove(removeGradeAdjustRequest);
        _db.SaveChanges();
    }
}
