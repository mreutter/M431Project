using SchulnetzAPI.Services.DTO;

namespace SchulnetzAPI.Services.Service;

public interface ISpecialisationService
{        /// <summary>
    /// Gets the Specialisation with the given id.
    /// </summary>
    /// <param name=\"id\"> The id of the looked up Specialisation.</param>
    /// <returns>The SpecialisationDto of the Model with the specified id.</returns>

    SpecialisationDto? GetSpecialisationById(int id);
        /// <summary>
    /// Gets all Specialisations.
    /// </summary>
    /// <returns> A list of all SpecialisationDtos.</returns>

    IEnumerable<SpecialisationDto> GetAllSpecialisations();
        /// <summary>
    /// Adds a Specialisation to the database via the CreateSpecialisationDto.
    /// </summary>
    /// <param name=\"CreateSpecialisationDto\">A Dto to be added to the database. </param>
    /// <returns> The id of the newly created Specialisation. </returns>

    int AddSpecialisation(CreateSpecialisationDto {modelName.ToLower()});
        /// <summary>
    /// Updates a Specialisation of the database via the UpdateSpecialisationDto.
    /// </summary>
    /// <param name=\"CreateSpecialisationDto\">The Dto to be changed in the database. </param>
    /// <returns> Whether or not the update was successful. </returns>

    bool UpdateSpecialisation(int id, UpdateSpecialisationDto {modelName.ToLower()});
        /// <summary>
    /// Deletes a Specialisation with the specified id.
    /// </summary>
    /// <param name=\"id\"> The id of the Specialisation to be deleted. </param>
    /// <returns> Wether or not the deletion was successful. </returns>

    bool DeleteSpecialisation(int id);

}
