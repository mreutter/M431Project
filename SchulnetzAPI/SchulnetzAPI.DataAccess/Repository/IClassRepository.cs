using SchulnetzAPI.DataAccess.Model; //Custom path?

namespace SchulnetzAPI.DataAccess.Repository; //Custom path?

public interface IClassRepository
{        /// <summary>
    /// Gets the Class with a specifed Id.
    /// </summary>
    /// <param name="id"> The Id of the Class to get. </param>
    /// <returns> The Class model with the specified Id. </returns>
    Class? GetClassById(int id);                /// <summary>
    /// Gets all Classs.
    /// </summary>
    /// <returns> A list of Class models. </returns>
    IEnumerable<Class> GetAllClasss();        /// <summary>
    /// Adds the given model to the Database.
    /// </summary>
    /// <param name="newClass"> The Class to get added. </param>
    void AddClass(Class newClass);        /// <summary>
    /// Updates the given Class with its new values.
    /// </summary>
    /// <param name="updateClass"> The Class containing the updated values. </param>
    void UpdateClass(Class updateClass);        /// <summary>
    /// Deletes the given Class.
    /// </summary>
    /// <param name="removeClass"> The Class to remove. </param>
    void DeleteClass(Class removeClass);
}
