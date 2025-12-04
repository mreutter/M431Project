using SchulnetzAPI.DataAccess.Model; //Custom path?

namespace SchulnetzAPI.DataAccess.Repository; //Custom path?

public interface ISubjectRepository
{        /// <summary>
    /// Gets the Subject with a specifed Id.
    /// </summary>
    /// <param name="id"> The Id of the Subject to get. </param>
    /// <returns> The Subject model with the specified Id. </returns>
    Subject? GetSubjectById(int id);                /// <summary>
    /// Gets all Subjects.
    /// </summary>
    /// <returns> A list of Subject models. </returns>
    IEnumerable<Subject> GetAllSubjects();        /// <summary>
    /// Adds the given model to the Database.
    /// </summary>
    /// <param name="newSubject"> The Subject to get added. </param>
    void AddSubject(Subject newSubject);        /// <summary>
    /// Updates the given Subject with its new values.
    /// </summary>
    /// <param name="updateSubject"> The Subject containing the updated values. </param>
    void UpdateSubject(Subject updateSubject);        /// <summary>
    /// Deletes the given Subject.
    /// </summary>
    /// <param name="removeSubject"> The Subject to remove. </param>
    void DeleteSubject(Subject removeSubject);
}
