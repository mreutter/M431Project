using SchulnetzAPI.DataAccess.Model;

namespace SchulnetzAPI.DataAccess.Repository.Abstract; //Custom path?

public interface ISubjectExecutionRepository
{        /// <summary>
    /// Gets the SubjectExecution with a specifed Id.
    /// </summary>
    /// <param name="id"> The Id of the SubjectExecution to get. </param>
    /// <returns> The SubjectExecution model with the specified Id. </returns>
    SubjectExecution? GetSubjectExecutionById(int id);                /// <summary>
    /// Gets all SubjectExecutions.
    /// </summary>
    /// <returns> A list of SubjectExecution models. </returns>
    IEnumerable<SubjectExecution> GetAllSubjectExecutions();        /// <summary>
    /// Adds the given model to the Database.
    /// </summary>
    /// <param name="newSubjectExecution"> The SubjectExecution to get added. </param>
    void AddSubjectExecution(SubjectExecution newSubjectExecution);        /// <summary>
    /// Updates the given SubjectExecution with its new values.
    /// </summary>
    /// <param name="updateSubjectExecution"> The SubjectExecution containing the updated values. </param>
    void UpdateSubjectExecution(SubjectExecution updateSubjectExecution);        /// <summary>
    /// Deletes the given SubjectExecution.
    /// </summary>
    /// <param name="removeSubjectExecution"> The SubjectExecution to remove. </param>
    void DeleteSubjectExecution(SubjectExecution removeSubjectExecution);

    IEnumerable<SubjectExecution> GetSubjectExecutionsByTeacherId(int id);
}
