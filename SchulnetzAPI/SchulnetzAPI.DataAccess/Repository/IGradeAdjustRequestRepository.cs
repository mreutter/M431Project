using SchulnetzAPI.DataAccess.Model; //Custom path?

namespace SchulnetzAPI.DataAccess.Repository; //Custom path?

public interface IGradeAdjustRequestRepository
{        /// <summary>
    /// Gets the GradeAdjustRequest with a specifed Id.
    /// </summary>
    /// <param name="id"> The Id of the GradeAdjustRequest to get. </param>
    /// <returns> The GradeAdjustRequest model with the specified Id. </returns>
    GradeAdjustRequest? GetGradeAdjustRequestById(int id);                /// <summary>
    /// Gets all GradeAdjustRequests.
    /// </summary>
    /// <returns> A list of GradeAdjustRequest models. </returns>
    IEnumerable<GradeAdjustRequest> GetAllGradeAdjustRequests();        /// <summary>
    /// Adds the given model to the Database.
    /// </summary>
    /// <param name="newGradeAdjustRequest"> The GradeAdjustRequest to get added. </param>
    void AddGradeAdjustRequest(GradeAdjustRequest newGradeAdjustRequest);        /// <summary>
    /// Updates the given GradeAdjustRequest with its new values.
    /// </summary>
    /// <param name="updateGradeAdjustRequest"> The GradeAdjustRequest containing the updated values. </param>
    void UpdateGradeAdjustRequest(GradeAdjustRequest updateGradeAdjustRequest);        /// <summary>
    /// Deletes the given GradeAdjustRequest.
    /// </summary>
    /// <param name="removeGradeAdjustRequest"> The GradeAdjustRequest to remove. </param>
    void DeleteGradeAdjustRequest(GradeAdjustRequest removeGradeAdjustRequest);
}
