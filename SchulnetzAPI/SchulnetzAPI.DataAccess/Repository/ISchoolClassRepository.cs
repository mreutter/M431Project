using SchulnetzAPI.DataAccess.Model; //Custom path?

namespace SchulnetzAPI.DataAccess.Repository; //Custom path?

public interface ISchoolClassRepository
{        /// <summary>
    /// Gets the SchoolClass with a specifed Id.
    /// </summary>
    /// <param name="id"> The Id of the SchoolClass to get. </param>
    /// <returns> The SchoolClass model with the specified Id. </returns>
    SchoolClass? GetSchoolClassById(int id);                /// <summary>
    /// Gets all SchoolClasss.
    /// </summary>
    /// <returns> A list of SchoolClass models. </returns>
    IEnumerable<SchoolClass> GetAllSchoolClasss();        /// <summary>
    /// Adds the given model to the Database.
    /// </summary>
    /// <param name="newSchoolClass"> The SchoolClass to get added. </param>
    void AddSchoolClass(SchoolClass newSchoolClass);        /// <summary>
    /// Updates the given SchoolClass with its new values.
    /// </summary>
    /// <param name="updateSchoolClass"> The SchoolClass containing the updated values. </param>
    void UpdateSchoolClass(SchoolClass updateSchoolClass);        /// <summary>
    /// Deletes the given SchoolClass.
    /// </summary>
    /// <param name="removeSchoolClass"> The SchoolClass to remove. </param>
    void DeleteSchoolClass(SchoolClass removeSchoolClass);
}
