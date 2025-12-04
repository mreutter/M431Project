using SchulnetzAPI.Services.DTO;

namespace SchulnetzAPI.Services.Service;

public interface IClassService
{        /// <summary>
    /// Gets the Class with the given id.
    /// </summary>
    /// <param name=\"id\"> The id of the looked up Class.</param>
    /// <returns>The ClassDto of the Model with the specified id.</returns>

    ClassDto? GetClassById(int id);
        /// <summary>
    /// Gets all Classs.
    /// </summary>
    /// <returns> A list of all ClassDtos.</returns>

    IEnumerable<ClassDto> GetAllClasss();
        /// <summary>
    /// Adds a Class to the database via the CreateClassDto.
    /// </summary>
    /// <param name=\"CreateClassDto\">A Dto to be added to the database. </param>
    /// <returns> The id of the newly created Class. </returns>

    int AddClass(CreateClassDto {modelName.ToLower()});
        /// <summary>
    /// Updates a Class of the database via the UpdateClassDto.
    /// </summary>
    /// <param name=\"CreateClassDto\">The Dto to be changed in the database. </param>
    /// <returns> Whether or not the update was successful. </returns>

    bool UpdateClass(int id, UpdateClassDto {modelName.ToLower()});
        /// <summary>
    /// Deletes a Class with the specified id.
    /// </summary>
    /// <param name=\"id\"> The id of the Class to be deleted. </param>
    /// <returns> Wether or not the deletion was successful. </returns>

    bool DeleteClass(int id);

}
