using SchulnetzAPI.DataAccess.Model; //Custom path?

namespace SchulnetzAPI.DataAccess.Repository; //Custom path?

public interface ISubjectAttendanceRepository
{        /// <summary>
    /// Gets the SubjectAttendance with a specifed Id.
    /// </summary>
    /// <param name="id"> The Id of the SubjectAttendance to get. </param>
    /// <returns> The SubjectAttendance model with the specified Id. </returns>
    SubjectAttendance? GetSubjectAttendanceById(int id);                /// <summary>
    /// Gets all SubjectAttendances.
    /// </summary>
    /// <returns> A list of SubjectAttendance models. </returns>
    IEnumerable<SubjectAttendance> GetAllSubjectAttendances();        /// <summary>
    /// Adds the given model to the Database.
    /// </summary>
    /// <param name="newSubjectAttendance"> The SubjectAttendance to get added. </param>
    void AddSubjectAttendance(SubjectAttendance newSubjectAttendance);        /// <summary>
    /// Updates the given SubjectAttendance with its new values.
    /// </summary>
    /// <param name="updateSubjectAttendance"> The SubjectAttendance containing the updated values. </param>
    void UpdateSubjectAttendance(SubjectAttendance updateSubjectAttendance);        /// <summary>
    /// Deletes the given SubjectAttendance.
    /// </summary>
    /// <param name="removeSubjectAttendance"> The SubjectAttendance to remove. </param>
    void DeleteSubjectAttendance(SubjectAttendance removeSubjectAttendance);
}
