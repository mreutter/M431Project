using SchulnetzAPI.Services.DTO;

namespace SchulnetzAPI.Services.Service;

public interface ITeacherService
{        /// <summary>
    /// Gets the Teacher with the given id.
    /// </summary>
    /// <param name=\"id\"> The id of the looked up Teacher.</param>
    /// <returns>The TeacherDto of the Model with the specified id.</returns>

    TeacherDto? GetTeacherById(int id);
        /// <summary>
    /// Gets all Teachers.
    /// </summary>
    /// <returns> A list of all TeacherDtos.</returns>

    IEnumerable<TeacherDto> GetAllTeachers();
        /// <summary>
    /// Adds a Teacher to the database via the CreateTeacherDto.
    /// </summary>
    /// <param name=\"CreateTeacherDto\">A Dto to be added to the database. </param>
    /// <returns> The id of the newly created Teacher. </returns>

    int AddTeacher(CreateTeacherDto {modelName.ToLower()});
        /// <summary>
    /// Updates a Teacher of the database via the UpdateTeacherDto.
    /// </summary>
    /// <param name=\"CreateTeacherDto\">The Dto to be changed in the database. </param>
    /// <returns> Whether or not the update was successful. </returns>

    bool UpdateTeacher(int id, UpdateTeacherDto {modelName.ToLower()});
        /// <summary>
    /// Deletes a Teacher with the specified id.
    /// </summary>
    /// <param name=\"id\"> The id of the Teacher to be deleted. </param>
    /// <returns> Wether or not the deletion was successful. </returns>

    bool DeleteTeacher(int id);

}
