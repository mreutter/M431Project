using SchulnetzAPI.DataAccess.Model; //Custom path?

namespace SchulnetzAPI.DataAccess.Repository; //Custom path?

public interface IDepartmentRepository
{        /// <summary>
    /// Gets the Department with a specifed Id.
    /// </summary>
    /// <param name="id"> The Id of the Department to get. </param>
    /// <returns> The Department model with the specified Id. </returns>
    Department? GetDepartmentById(int id);                /// <summary>
    /// Gets all Departments.
    /// </summary>
    /// <returns> A list of Department models. </returns>
    IEnumerable<Department> GetAllDepartments();        /// <summary>
    /// Adds the given model to the Database.
    /// </summary>
    /// <param name="newDepartment"> The Department to get added. </param>
    void AddDepartment(Department newDepartment);        /// <summary>
    /// Updates the given Department with its new values.
    /// </summary>
    /// <param name="updateDepartment"> The Department containing the updated values. </param>
    void UpdateDepartment(Department updateDepartment);        /// <summary>
    /// Deletes the given Department.
    /// </summary>
    /// <param name="removeDepartment"> The Department to remove. </param>
    void DeleteDepartment(Department removeDepartment);
}
