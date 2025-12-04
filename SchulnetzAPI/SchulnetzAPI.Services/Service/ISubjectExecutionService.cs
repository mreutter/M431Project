using SchulnetzAPI.Services.DTO;

namespace SchulnetzAPI.Services.Service;

public interface ISubjectExecutionService
{        /// <summary>
    /// Gets the SubjectExecution with the given id.
    /// </summary>
    /// <param name=\"id\"> The id of the looked up SubjectExecution.</param>
    /// <returns>The SubjectExecutionDto of the Model with the specified id.</returns>

    SubjectExecutionDto? GetSubjectExecutionById(int id);
        /// <summary>
    /// Gets all SubjectExecutions.
    /// </summary>
    /// <returns> A list of all SubjectExecutionDtos.</returns>

    IEnumerable<SubjectExecutionDto> GetAllSubjectExecutions();
        /// <summary>
    /// Adds a SubjectExecution to the database via the CreateSubjectExecutionDto.
    /// </summary>
    /// <param name=\"CreateSubjectExecutionDto\">A Dto to be added to the database. </param>
    /// <returns> The id of the newly created SubjectExecution. </returns>

    int AddSubjectExecution(CreateSubjectExecutionDto {modelName.ToLower()});
        /// <summary>
    /// Updates a SubjectExecution of the database via the UpdateSubjectExecutionDto.
    /// </summary>
    /// <param name=\"CreateSubjectExecutionDto\">The Dto to be changed in the database. </param>
    /// <returns> Whether or not the update was successful. </returns>

    bool UpdateSubjectExecution(int id, UpdateSubjectExecutionDto {modelName.ToLower()});
        /// <summary>
    /// Deletes a SubjectExecution with the specified id.
    /// </summary>
    /// <param name=\"id\"> The id of the SubjectExecution to be deleted. </param>
    /// <returns> Wether or not the deletion was successful. </returns>

    bool DeleteSubjectExecution(int id);

}
