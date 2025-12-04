using SchulnetzAPI.Services.DTO;

namespace SchulnetzAPI.Services.Service;

public interface IGradeService
{        /// <summary>
    /// Gets the Grade with the given id.
    /// </summary>
    /// <param name=\"id\"> The id of the looked up Grade.</param>
    /// <returns>The GradeDto of the Model with the specified id.</returns>

    GradeDto? GetGradeById(int id);
        /// <summary>
    /// Gets all Grades.
    /// </summary>
    /// <returns> A list of all GradeDtos.</returns>

    IEnumerable<GradeDto> GetAllGrades();
        /// <summary>
    /// Adds a Grade to the database via the CreateGradeDto.
    /// </summary>
    /// <param name=\"CreateGradeDto\">A Dto to be added to the database. </param>
    /// <returns> The id of the newly created Grade. </returns>

    int AddGrade(CreateGradeDto {modelName.ToLower()});
        /// <summary>
    /// Updates a Grade of the database via the UpdateGradeDto.
    /// </summary>
    /// <param name=\"CreateGradeDto\">The Dto to be changed in the database. </param>
    /// <returns> Whether or not the update was successful. </returns>

    bool UpdateGrade(int id, UpdateGradeDto {modelName.ToLower()});
        /// <summary>
    /// Deletes a Grade with the specified id.
    /// </summary>
    /// <param name=\"id\"> The id of the Grade to be deleted. </param>
    /// <returns> Wether or not the deletion was successful. </returns>

    bool DeleteGrade(int id);

}
