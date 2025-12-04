using SchulnetzAPI.Services.DTO;

namespace SchulnetzAPI.Services.Service;

public interface IVicePrincipalService
{        /// <summary>
    /// Gets the VicePrincipal with the given id.
    /// </summary>
    /// <param name=\"id\"> The id of the looked up VicePrincipal.</param>
    /// <returns>The VicePrincipalDto of the Model with the specified id.</returns>

    VicePrincipalDto? GetVicePrincipalById(int id);
        /// <summary>
    /// Gets all VicePrincipals.
    /// </summary>
    /// <returns> A list of all VicePrincipalDtos.</returns>

    IEnumerable<VicePrincipalDto> GetAllVicePrincipals();
        /// <summary>
    /// Adds a VicePrincipal to the database via the CreateVicePrincipalDto.
    /// </summary>
    /// <param name=\"CreateVicePrincipalDto\">A Dto to be added to the database. </param>
    /// <returns> The id of the newly created VicePrincipal. </returns>

    int AddVicePrincipal(CreateVicePrincipalDto {modelName.ToLower()});
        /// <summary>
    /// Updates a VicePrincipal of the database via the UpdateVicePrincipalDto.
    /// </summary>
    /// <param name=\"CreateVicePrincipalDto\">The Dto to be changed in the database. </param>
    /// <returns> Whether or not the update was successful. </returns>

    bool UpdateVicePrincipal(int id, UpdateVicePrincipalDto {modelName.ToLower()});
        /// <summary>
    /// Deletes a VicePrincipal with the specified id.
    /// </summary>
    /// <param name=\"id\"> The id of the VicePrincipal to be deleted. </param>
    /// <returns> Wether or not the deletion was successful. </returns>

    bool DeleteVicePrincipal(int id);

}
