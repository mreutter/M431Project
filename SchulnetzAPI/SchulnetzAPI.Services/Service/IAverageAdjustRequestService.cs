using SchulnetzAPI.Services.DTO;

namespace SchulnetzAPI.Services.Service;

public interface IAverageAdjustRequestService
{        /// <summary>
    /// Gets the AverageAdjustRequest with the given id.
    /// </summary>
    /// <param name=\"id\"> The id of the looked up AverageAdjustRequest.</param>
    /// <returns>The AverageAdjustRequestDto of the Model with the specified id.</returns>

    AverageAdjustRequestDto? GetAverageAdjustRequestById(int id);
        /// <summary>
    /// Gets all AverageAdjustRequests.
    /// </summary>
    /// <returns> A list of all AverageAdjustRequestDtos.</returns>

    IEnumerable<AverageAdjustRequestDto> GetAllAverageAdjustRequests();
        /// <summary>
    /// Adds a AverageAdjustRequest to the database via the CreateAverageAdjustRequestDto.
    /// </summary>
    /// <param name=\"CreateAverageAdjustRequestDto\">A Dto to be added to the database. </param>
    /// <returns> The id of the newly created AverageAdjustRequest. </returns>

    int AddAverageAdjustRequest(CreateAverageAdjustRequestDto {modelName.ToLower()});
        /// <summary>
    /// Updates a AverageAdjustRequest of the database via the UpdateAverageAdjustRequestDto.
    /// </summary>
    /// <param name=\"CreateAverageAdjustRequestDto\">The Dto to be changed in the database. </param>
    /// <returns> Whether or not the update was successful. </returns>

    bool UpdateAverageAdjustRequest(int id, UpdateAverageAdjustRequestDto {modelName.ToLower()});
        /// <summary>
    /// Deletes a AverageAdjustRequest with the specified id.
    /// </summary>
    /// <param name=\"id\"> The id of the AverageAdjustRequest to be deleted. </param>
    /// <returns> Wether or not the deletion was successful. </returns>

    bool DeleteAverageAdjustRequest(int id);

}
