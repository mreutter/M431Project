using SchulnetzAPI.DataAccess.Model; //Custom path?

namespace SchulnetzAPI.DataAccess.Repository; //Custom path?

public interface IVicePrincipalRepository
{        /// <summary>
    /// Gets the VicePrincipal with a specifed Id.
    /// </summary>
    /// <param name="id"> The Id of the VicePrincipal to get. </param>
    /// <returns> The VicePrincipal model with the specified Id. </returns>
    VicePrincipal? GetVicePrincipalById(int id);                /// <summary>
    /// Gets all VicePrincipals.
    /// </summary>
    /// <returns> A list of VicePrincipal models. </returns>
    IEnumerable<VicePrincipal> GetAllVicePrincipals();        /// <summary>
    /// Adds the given model to the Database.
    /// </summary>
    /// <param name="newVicePrincipal"> The VicePrincipal to get added. </param>
    void AddVicePrincipal(VicePrincipal newVicePrincipal);        /// <summary>
    /// Updates the given VicePrincipal with its new values.
    /// </summary>
    /// <param name="updateVicePrincipal"> The VicePrincipal containing the updated values. </param>
    void UpdateVicePrincipal(VicePrincipal updateVicePrincipal);        /// <summary>
    /// Deletes the given VicePrincipal.
    /// </summary>
    /// <param name="removeVicePrincipal"> The VicePrincipal to remove. </param>
    void DeleteVicePrincipal(VicePrincipal removeVicePrincipal);
}
