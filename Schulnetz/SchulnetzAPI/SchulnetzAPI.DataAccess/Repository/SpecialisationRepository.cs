using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository.Abstract;

namespace SchulnetzAPI.DataAccess.Repository;

public class SpecialisationRepository : ISpecialisationRepository
{
    private readonly DBContext _db;

    /// <summary>
    /// Sets the DbContext reference.
    /// </summary>
    /// <param name="db">The database context to be used for data operations.</param>
    public SpecialisationRepository(DBContext db)
    {
        _db = db;
    }    

    /// <inheritdoc />
    public Specialisation? GetSpecialisationById(int id)
    {
        return _db.Specialisations.Find(id);
    }    

    /// <inheritdoc />
    public IEnumerable<Specialisation> GetAllSpecialisations()
    {
        return _db.Specialisations.ToList();
    }    

    /// <inheritdoc />
    public void AddSpecialisation(Specialisation newSpecialisation)
    {
        _db.Specialisations.Add(newSpecialisation);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void UpdateSpecialisation(Specialisation updateSpecialisation)
    {
        _db.Specialisations.Update(updateSpecialisation);
        _db.SaveChanges();
    }    

    /// <inheritdoc />
    public void DeleteSpecialisation(Specialisation removeSpecialisation)
    {
        _db.Specialisations.Remove(removeSpecialisation);
        _db.SaveChanges();
    }
}
