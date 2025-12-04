using SchulnetzAPI.Services.DTO;

namespace SchulnetzAPI.Services.Service;

public interface ISubjectAttendanceService
{        /// <summary>
    /// Gets the SubjectAttendance with the given id.
    /// </summary>
    /// <param name=\"id\"> The id of the looked up SubjectAttendance.</param>
    /// <returns>The SubjectAttendanceDto of the Model with the specified id.</returns>

    SubjectAttendanceDto? GetSubjectAttendanceById(int id);
        /// <summary>
    /// Gets all SubjectAttendances.
    /// </summary>
    /// <returns> A list of all SubjectAttendanceDtos.</returns>

    IEnumerable<SubjectAttendanceDto> GetAllSubjectAttendances();
        /// <summary>
    /// Adds a SubjectAttendance to the database via the CreateSubjectAttendanceDto.
    /// </summary>
    /// <param name=\"CreateSubjectAttendanceDto\">A Dto to be added to the database. </param>
    /// <returns> The id of the newly created SubjectAttendance. </returns>

    int AddSubjectAttendance(CreateSubjectAttendanceDto {modelName.ToLower()});
        /// <summary>
    /// Updates a SubjectAttendance of the database via the UpdateSubjectAttendanceDto.
    /// </summary>
    /// <param name=\"CreateSubjectAttendanceDto\">The Dto to be changed in the database. </param>
    /// <returns> Whether or not the update was successful. </returns>

    bool UpdateSubjectAttendance(int id, UpdateSubjectAttendanceDto {modelName.ToLower()});
        /// <summary>
    /// Deletes a SubjectAttendance with the specified id.
    /// </summary>
    /// <param name=\"id\"> The id of the SubjectAttendance to be deleted. </param>
    /// <returns> Wether or not the deletion was successful. </returns>

    bool DeleteSubjectAttendance(int id);

}
