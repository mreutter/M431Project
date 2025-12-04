using SchulnetzAPI.Services.DTO;

namespace SchulnetzAPI.Services.Service;

public interface IStatusService
{        /// <summary>
    /// Gets the Status with the given id.
    /// </summary>
    /// <param name=\"id\"> The id of the looked up Status.</param>
    /// <returns>The StatusDto of the Model with the specified id.</returns>

    StatusDto? GetStatusById(int id);
        /// <summary>
    /// Gets all Statuss.
    /// </summary>
    /// <returns> A list of all StatusDtos.</returns>

    IEnumerable<StatusDto> GetAllStatuss();
        /// <summary>
    /// Adds a Status to the database via the CreateStatusDto.
    /// </summary>
    /// <param name=\"CreateStatusDto\">A Dto to be added to the database. </param>
    /// <returns> The id of the newly created Status. </returns>

    int AddStatus(CreateStatusDto {modelName.ToLower()});
        /// <summary>
    /// Updates a Status of the database via the UpdateStatusDto.
    /// </summary>
    /// <param name=\"CreateStatusDto\">The Dto to be changed in the database. </param>
    /// <returns> Whether or not the update was successful. </returns>

    bool UpdateStatus(int id, UpdateStatusDto {modelName.ToLower()});
        /// <summary>
    /// Deletes a Status with the specified id.
    /// </summary>
    /// <param name=\"id\"> The id of the Status to be deleted. </param>
    /// <returns> Wether or not the deletion was successful. </returns>

    bool DeleteStatus(int id);

}
