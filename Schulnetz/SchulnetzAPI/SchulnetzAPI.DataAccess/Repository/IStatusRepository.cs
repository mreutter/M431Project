using SchulnetzAPI.DataAccess.Model; //Custom path?

namespace SchulnetzAPI.DataAccess.Repository; //Custom path?

public interface IStatusRepository
{        /// <summary>
    /// Gets the Status with a specifed Id.
    /// </summary>
    /// <param name="id"> The Id of the Status to get. </param>
    /// <returns> The Status model with the specified Id. </returns>
    Status? GetStatusById(int id);                /// <summary>
    /// Gets all Statuss.
    /// </summary>
    /// <returns> A list of Status models. </returns>
    IEnumerable<Status> GetAllStatuss();        /// <summary>
    /// Adds the given model to the Database.
    /// </summary>
    /// <param name="newStatus"> The Status to get added. </param>
    void AddStatus(Status newStatus);        /// <summary>
    /// Updates the given Status with its new values.
    /// </summary>
    /// <param name="updateStatus"> The Status containing the updated values. </param>
    void UpdateStatus(Status updateStatus);        /// <summary>
    /// Deletes the given Status.
    /// </summary>
    /// <param name="removeStatus"> The Status to remove. </param>
    void DeleteStatus(Status removeStatus);
}
