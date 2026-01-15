using SchulnetzAPI.DataAccess.Model;

namespace SchulnetzAPI.DataAccess.Repository.Abstract; //Custom path?

public interface IAverageAdjustRequestRepository
{        /// <summary>
    /// Gets the AverageAdjustRequest with a specifed Id.
    /// </summary>
    /// <param name="id"> The Id of the AverageAdjustRequest to get. </param>
    /// <returns> The AverageAdjustRequest model with the specified Id. </returns>
    AverageAdjustRequest? GetAverageAdjustRequestById(int id);                
    /// <summary>
    /// Gets all AverageAdjustRequests.
    /// </summary>
    /// <returns> A list of AverageAdjustRequest models. </returns>
    IEnumerable<AverageAdjustRequest> GetAllAverageAdjustRequests();        
    /// <summary>
    /// Adds the given model to the Database.
    /// </summary>
    /// <param name="newAverageAdjustRequest"> The AverageAdjustRequest to get added. </param>
    void AddAverageAdjustRequest(AverageAdjustRequest newAverageAdjustRequest);        
    /// <summary>
    /// Updates the given AverageAdjustRequest with its new values.
    /// </summary>
    /// <param name="updateAverageAdjustRequest"> The AverageAdjustRequest containing the updated values. </param>
    void UpdateAverageAdjustRequest(AverageAdjustRequest updateAverageAdjustRequest);        
    /// <summary>
    /// Deletes the given AverageAdjustRequest.
    /// </summary>
    /// <param name="removeAverageAdjustRequest"> The AverageAdjustRequest to remove. </param>
    void DeleteAverageAdjustRequest(AverageAdjustRequest removeAverageAdjustRequest);
}
