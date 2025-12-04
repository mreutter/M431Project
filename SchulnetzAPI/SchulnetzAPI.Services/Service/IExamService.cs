using SchulnetzAPI.Services.DTO;

namespace SchulnetzAPI.Services.Service;

public interface IExamService
{        /// <summary>
    /// Gets the Exam with the given id.
    /// </summary>
    /// <param name=\"id\"> The id of the looked up Exam.</param>
    /// <returns>The ExamDto of the Model with the specified id.</returns>

    ExamDto? GetExamById(int id);
        /// <summary>
    /// Gets all Exams.
    /// </summary>
    /// <returns> A list of all ExamDtos.</returns>

    IEnumerable<ExamDto> GetAllExams();
        /// <summary>
    /// Adds a Exam to the database via the CreateExamDto.
    /// </summary>
    /// <param name=\"CreateExamDto\">A Dto to be added to the database. </param>
    /// <returns> The id of the newly created Exam. </returns>

    int AddExam(CreateExamDto {modelName.ToLower()});
        /// <summary>
    /// Updates a Exam of the database via the UpdateExamDto.
    /// </summary>
    /// <param name=\"CreateExamDto\">The Dto to be changed in the database. </param>
    /// <returns> Whether or not the update was successful. </returns>

    bool UpdateExam(int id, UpdateExamDto {modelName.ToLower()});
        /// <summary>
    /// Deletes a Exam with the specified id.
    /// </summary>
    /// <param name=\"id\"> The id of the Exam to be deleted. </param>
    /// <returns> Wether or not the deletion was successful. </returns>

    bool DeleteExam(int id);

}
