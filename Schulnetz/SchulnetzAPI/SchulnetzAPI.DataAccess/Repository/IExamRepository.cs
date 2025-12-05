using SchulnetzAPI.DataAccess.Model; //Custom path?

namespace SchulnetzAPI.DataAccess.Repository; //Custom path?

public interface IExamRepository
{        /// <summary>
    /// Gets the Exam with a specifed Id.
    /// </summary>
    /// <param name="id"> The Id of the Exam to get. </param>
    /// <returns> The Exam model with the specified Id. </returns>
    Exam? GetExamById(int id);                /// <summary>
    /// Gets all Exams.
    /// </summary>
    /// <returns> A list of Exam models. </returns>
    IEnumerable<Exam> GetAllExams();        /// <summary>
    /// Adds the given model to the Database.
    /// </summary>
    /// <param name="newExam"> The Exam to get added. </param>
    void AddExam(Exam newExam);        /// <summary>
    /// Updates the given Exam with its new values.
    /// </summary>
    /// <param name="updateExam"> The Exam containing the updated values. </param>
    void UpdateExam(Exam updateExam);        /// <summary>
    /// Deletes the given Exam.
    /// </summary>
    /// <param name="removeExam"> The Exam to remove. </param>
    void DeleteExam(Exam removeExam);
}
