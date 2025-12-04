using SchulnetzAPI.Services.DTO;

namespace SchulnetzAPI.Services.Service;

public interface ISubjectService
{        /// <summary>
    /// Gets the Subject with the given id.
    /// </summary>
    /// <param name=\"id\"> The id of the looked up Subject.</param>
    /// <returns>The SubjectDto of the Model with the specified id.</returns>

    SubjectDto? GetSubjectById(int id);
        /// <summary>
    /// Gets all Subjects.
    /// </summary>
    /// <returns> A list of all SubjectDtos.</returns>

    IEnumerable<SubjectDto> GetAllSubjects();
        /// <summary>
    /// Adds a Subject to the database via the CreateSubjectDto.
    /// </summary>
    /// <param name=\"CreateSubjectDto\">A Dto to be added to the database. </param>
    /// <returns> The id of the newly created Subject. </returns>

    int AddSubject(CreateSubjectDto {modelName.ToLower()});
        /// <summary>
    /// Updates a Subject of the database via the UpdateSubjectDto.
    /// </summary>
    /// <param name=\"CreateSubjectDto\">The Dto to be changed in the database. </param>
    /// <returns> Whether or not the update was successful. </returns>

    bool UpdateSubject(int id, UpdateSubjectDto {modelName.ToLower()});
        /// <summary>
    /// Deletes a Subject with the specified id.
    /// </summary>
    /// <param name=\"id\"> The id of the Subject to be deleted. </param>
    /// <returns> Wether or not the deletion was successful. </returns>

    bool DeleteSubject(int id);

}
