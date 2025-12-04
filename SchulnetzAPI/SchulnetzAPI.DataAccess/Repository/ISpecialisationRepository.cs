using SchulnetzAPI.DataAccess.Model; //Custom path?

namespace SchulnetzAPI.DataAccess.Repository; //Custom path?

public interface ISpecialisationRepository
{        /// <summary>
    /// Gets the Specialisation with a specifed Id.
    /// </summary>
    /// <param name="id"> The Id of the Specialisation to get. </param>
    /// <returns> The Specialisation model with the specified Id. </returns>
    Specialisation? GetSpecialisationById(int id);                /// <summary>
    /// Gets all Specialisations.
    /// </summary>
    /// <returns> A list of Specialisation models. </returns>
    IEnumerable<Specialisation> GetAllSpecialisations();        /// <summary>
    /// Adds the given model to the Database.
    /// </summary>
    /// <param name="newSpecialisation"> The Specialisation to get added. </param>
    void AddSpecialisation(Specialisation newSpecialisation);        /// <summary>
    /// Updates the given Specialisation with its new values.
    /// </summary>
    /// <param name="updateSpecialisation"> The Specialisation containing the updated values. </param>
    void UpdateSpecialisation(Specialisation updateSpecialisation);        /// <summary>
    /// Deletes the given Specialisation.
    /// </summary>
    /// <param name="removeSpecialisation"> The Specialisation to remove. </param>
    void DeleteSpecialisation(Specialisation removeSpecialisation);
}
