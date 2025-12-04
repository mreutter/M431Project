using SchulnetzAPI.Services.DTO;

namespace SchulnetzAPI.Services.Service;

public interface IDepartmentService
{        /// <summary>
    /// Gets the Department with the given id.
    /// </summary>
    /// <param name=\"id\"> The id of the looked up Department.</param>
    /// <returns>The DepartmentDto of the Model with the specified id.</returns>

    DepartmentDto? GetDepartmentById(int id);
        /// <summary>
    /// Gets all Departments.
    /// </summary>
    /// <returns> A list of all DepartmentDtos.</returns>

    IEnumerable<DepartmentDto> GetAllDepartments();
        /// <summary>
    /// Adds a Department to the database via the CreateDepartmentDto.
    /// </summary>
    /// <param name=\"CreateDepartmentDto\">A Dto to be added to the database. </param>
    /// <returns> The id of the newly created Department. </returns>

    int AddDepartment(CreateDepartmentDto {modelName.ToLower()});
        /// <summary>
    /// Updates a Department of the database via the UpdateDepartmentDto.
    /// </summary>
    /// <param name=\"CreateDepartmentDto\">The Dto to be changed in the database. </param>
    /// <returns> Whether or not the update was successful. </returns>

    bool UpdateDepartment(int id, UpdateDepartmentDto {modelName.ToLower()});
        /// <summary>
    /// Deletes a Department with the specified id.
    /// </summary>
    /// <param name=\"id\"> The id of the Department to be deleted. </param>
    /// <returns> Wether or not the deletion was successful. </returns>

    bool DeleteDepartment(int id);

}
