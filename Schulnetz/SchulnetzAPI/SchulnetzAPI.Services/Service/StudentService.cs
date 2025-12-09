using SchulnetzAPI.DataAccess.Model;
using Schulnetz.Shared.DTO.Student;
using SchulnetzAPI.DataAccess.Repository.Abstract;
using SchulnetzAPI.Services.Service.Abstract;

namespace SchulnetzAPI.Services.Service;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;

    public StudentService(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    private StudentDto ToDto(Student student)
    {
        return new StudentDto
        {
        ClassId = student.ClassId,
        Firstname = student.Firstname,
        Lastname = student.Lastname,

        };
    }

    private Student ToModel(CreateStudentDto student)
    {
        return new Student
        {
        ClassId = student.ClassId,
        Firstname = student.Firstname,
        Lastname = student.Lastname,

        };
    }    

    /// <inheritdoc />

    public StudentDto? GetStudentById(int id)
    {
        Student? student = _studentRepository.GetStudentById(id);
        if (student == null) return null;
        StudentDto studentDto = ToDto(student);
        return studentDto;
    }
    

    /// <inheritdoc />

    public IEnumerable<StudentDto> GetAllStudents()
    {
        return _studentRepository.GetAllStudents().Select(x => ToDto(x));
    }
    

    /// <inheritdoc />

    public int AddStudent(CreateStudentDto student)
    {
        Student createdStudent = ToModel(student);
        _studentRepository.AddStudent(createdStudent);
        return createdStudent.Id;
    }
    

    /// <inheritdoc />

    public bool UpdateStudent(int id, UpdateStudentDto student)
    {
        Student studentToUpdate = _studentRepository.GetStudentById(id);
        if (studentToUpdate == null) return false;
        //Conversion
        _studentRepository.UpdateStudent(studentToUpdate);
        return true;
    }
    

    /// <inheritdoc />

    public bool DeleteStudent(int id)
    {
        Student student = _studentRepository.GetStudentById(id);
        if (student == null) return false;
        _studentRepository.DeleteStudent(student);
        return true;
    }

}
