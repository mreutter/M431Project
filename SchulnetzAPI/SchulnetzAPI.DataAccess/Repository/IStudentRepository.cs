using SchulnetzAPI.DataAccess.Model; //Custom path?

namespace SchulnetzAPI.DataAccess.Repository; //Custom path?

public interface IStudentRepository
{        /// <summary>
    /// Gets the Student with a specifed Id.
    /// </summary>
    /// <param name="id"> The Id of the Student to get. </param>
    /// <returns> The Student model with the specified Id. </returns>
    Student? GetStudentById(int id);                /// <summary>
    /// Gets all Students.
    /// </summary>
    /// <returns> A list of Student models. </returns>
    IEnumerable<Student> GetAllStudents();        /// <summary>
    /// Adds the given model to the Database.
    /// </summary>
    /// <param name="newStudent"> The Student to get added. </param>
    void AddStudent(Student newStudent);        /// <summary>
    /// Updates the given Student with its new values.
    /// </summary>
    /// <param name="updateStudent"> The Student containing the updated values. </param>
    void UpdateStudent(Student updateStudent);        /// <summary>
    /// Deletes the given Student.
    /// </summary>
    /// <param name="removeStudent"> The Student to remove. </param>
    void DeleteStudent(Student removeStudent);
}
