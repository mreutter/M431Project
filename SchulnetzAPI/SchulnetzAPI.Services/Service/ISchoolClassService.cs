using SchulnetzAPI.Services.DTO;

namespace SchulnetzAPI.Services.Service;

public interface ISchoolClassService
{        /// <summary>
    /// Gets the SchoolClass with the given id.
    /// </summary>
    /// <param name=\"id\"> The id of the looked up SchoolClass.</param>
    /// <returns>The SchoolClassDto of the Model with the specified id.</returns>

    SchoolClassDto? GetSchoolClassById(int id);
        /// <summary>
    /// Gets all SchoolClasss.
    /// </summary>
    /// <returns> A list of all SchoolClassDtos.</returns>

    IEnumerable<SchoolClassDto> GetAllSchoolClasss();
        /// <summary>
    /// Adds a SchoolClass to the database via the CreateSchoolClassDto.
    /// </summary>
    /// <param name=\"CreateSchoolClassDto\">A Dto to be added to the database. </param>
    /// <returns> The id of the newly created SchoolClass. </returns>

    int AddSchoolClass(CreateSchoolClassDto {modelName.ToLower()});
        /// <summary>
    /// Updates a SchoolClass of the database via the UpdateSchoolClassDto.
    /// </summary>
    /// <param name=\"CreateSchoolClassDto\">The Dto to be changed in the database. </param>
    /// <returns> Whether or not the update was successful. </returns>

    bool UpdateSchoolClass(int id, UpdateSchoolClassDto {modelName.ToLower()});
        /// <summary>
    /// Deletes a SchoolClass with the specified id.
    /// </summary>
    /// <param name=\"id\"> The id of the SchoolClass to be deleted. </param>
    /// <returns> Wether or not the deletion was successful. </returns>

    bool DeleteSchoolClass(int id);

}
