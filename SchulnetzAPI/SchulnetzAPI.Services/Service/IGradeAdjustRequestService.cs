using SchulnetzAPI.Services.DTO;

namespace SchulnetzAPI.Services.Service;

public interface IGradeAdjustRequestService
{        /// <summary>
    /// Gets the GradeAdjustRequest with the given id.
    /// </summary>
    /// <param name=\"id\"> The id of the looked up GradeAdjustRequest.</param>
    /// <returns>The GradeAdjustRequestDto of the Model with the specified id.</returns>

    GradeAdjustRequestDto? GetGradeAdjustRequestById(int id);
        /// <summary>
    /// Gets all GradeAdjustRequests.
    /// </summary>
    /// <returns> A list of all GradeAdjustRequestDtos.</returns>

    IEnumerable<GradeAdjustRequestDto> GetAllGradeAdjustRequests();
        /// <summary>
    /// Adds a GradeAdjustRequest to the database via the CreateGradeAdjustRequestDto.
    /// </summary>
    /// <param name=\"CreateGradeAdjustRequestDto\">A Dto to be added to the database. </param>
    /// <returns> The id of the newly created GradeAdjustRequest. </returns>

    int AddGradeAdjustRequest(CreateGradeAdjustRequestDto {modelName.ToLower()});
        /// <summary>
    /// Updates a GradeAdjustRequest of the database via the UpdateGradeAdjustRequestDto.
    /// </summary>
    /// <param name=\"CreateGradeAdjustRequestDto\">The Dto to be changed in the database. </param>
    /// <returns> Whether or not the update was successful. </returns>

    bool UpdateGradeAdjustRequest(int id, UpdateGradeAdjustRequestDto {modelName.ToLower()});
        /// <summary>
    /// Deletes a GradeAdjustRequest with the specified id.
    /// </summary>
    /// <param name=\"id\"> The id of the GradeAdjustRequest to be deleted. </param>
    /// <returns> Wether or not the deletion was successful. </returns>

    bool DeleteGradeAdjustRequest(int id);

}
