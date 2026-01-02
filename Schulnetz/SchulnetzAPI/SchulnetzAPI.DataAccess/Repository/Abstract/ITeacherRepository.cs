using SchulnetzAPI.DataAccess.Model;

namespace SchulnetzAPI.DataAccess.Repository.Abstract; //Custom path?

public interface ITeacherRepository
{        /// <summary>
    /// Gets the Teacher with a specifed Id.
    /// </summary>
    /// <param name="id"> The Id of the Teacher to get. </param>
    /// <returns> The Teacher model with the specified Id. </returns>
    Teacher? GetTeacherById(int id);                /// <summary>
    /// Gets all Teachers.
    /// </summary>
    /// <returns> A list of Teacher models. </returns>
    IEnumerable<Teacher> GetAllTeachers();        /// <summary>
    /// Adds the given model to the Database.
    /// </summary>
    /// <param name="newTeacher"> The Teacher to get added. </param>
    void AddTeacher(Teacher newTeacher);        /// <summary>
    /// Updates the given Teacher with its new values.
    /// </summary>
    /// <param name="updateTeacher"> The Teacher containing the updated values. </param>
    void UpdateTeacher(Teacher updateTeacher);        /// <summary>
    /// Deletes the given Teacher.
    /// </summary>
    /// <param name="removeTeacher"> The Teacher to remove. </param>
    void DeleteTeacher(Teacher removeTeacher);

    /// <summary>
    /// Liefert einen Teacher anhand der Email (oder null).
    /// Wird für Registrierung & Invite benötigt.
    /// </summary>
    Teacher? GetByEmail(string email);
}
