using SchulnetzAPI.DataAccess.Model; //Custom path?

namespace SchulnetzAPI.DataAccess.Repository; //Custom path?

public interface IGradeRepository
{        /// <summary>
    /// Gets the Grade with a specifed Id.
    /// </summary>
    /// <param name="id"> The Id of the Grade to get. </param>
    /// <returns> The Grade model with the specified Id. </returns>
    Grade? GetGradeById(int id);                /// <summary>
    /// Gets all Grades.
    /// </summary>
    /// <returns> A list of Grade models. </returns>
    IEnumerable<Grade> GetAllGrades();        /// <summary>
    /// Adds the given model to the Database.
    /// </summary>
    /// <param name="newGrade"> The Grade to get added. </param>
    void AddGrade(Grade newGrade);        /// <summary>
    /// Updates the given Grade with its new values.
    /// </summary>
    /// <param name="updateGrade"> The Grade containing the updated values. </param>
    void UpdateGrade(Grade updateGrade);        /// <summary>
    /// Deletes the given Grade.
    /// </summary>
    /// <param name="removeGrade"> The Grade to remove. </param>
    void DeleteGrade(Grade removeGrade);
}
