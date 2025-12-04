using SchulnetzAPI.Services.DTO;

namespace SchulnetzAPI.Services.Service;

public interface IStudentService
{        /// <summary>
    /// Gets the Student with the given id.
    /// </summary>
    /// <param name=\"id\"> The id of the looked up Student.</param>
    /// <returns>The StudentDto of the Model with the specified id.</returns>

    StudentDto? GetStudentById(int id);
        /// <summary>
    /// Gets all Students.
    /// </summary>
    /// <returns> A list of all StudentDtos.</returns>

    IEnumerable<StudentDto> GetAllStudents();
        /// <summary>
    /// Adds a Student to the database via the CreateStudentDto.
    /// </summary>
    /// <param name=\"CreateStudentDto\">A Dto to be added to the database. </param>
    /// <returns> The id of the newly created Student. </returns>

    int AddStudent(CreateStudentDto {modelName.ToLower()});
        /// <summary>
    /// Updates a Student of the database via the UpdateStudentDto.
    /// </summary>
    /// <param name=\"CreateStudentDto\">The Dto to be changed in the database. </param>
    /// <returns> Whether or not the update was successful. </returns>

    bool UpdateStudent(int id, UpdateStudentDto {modelName.ToLower()});
        /// <summary>
    /// Deletes a Student with the specified id.
    /// </summary>
    /// <param name=\"id\"> The id of the Student to be deleted. </param>
    /// <returns> Wether or not the deletion was successful. </returns>

    bool DeleteStudent(int id);

}
