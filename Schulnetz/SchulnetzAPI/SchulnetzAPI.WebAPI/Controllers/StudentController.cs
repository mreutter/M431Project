using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schulnetz.Shared.DTO.Student;
using SchulnetzAPI.Services.Service;
using SchulnetzAPI.Services.Service.Abstract; //Custom Folder name

namespace SchulnetzAPI.WebAPI.Controllers; //Custom Path

[Route("api/[controller]")] //Custom Route
[ApiController]
/*[Authorize]*/
public class Student : ControllerBase
{
    private readonly IStudentService _studentService;
    /// <summary>
    /// Constructor to enable the dependency injection of <see cref="StudentService"/>.
    /// </summary>
    /// <param name="studentService">The reference to the StudentService.</param>
    public Student(IStudentService studentService)
    {
        _studentService = studentService;
    }

    //Comments for all crud
    [HttpGet("{id}")]
    public ActionResult<StudentDto?> GetStudentById(int id)
    {
        StudentDto? studentService = _studentService.GetStudentById(id);
        return studentService == null ? NotFound() : Ok(studentService);
    }


    [HttpGet]
    public ActionResult<IEnumerable<StudentDto>> GetAllStudents()
    {
        return Ok(_studentService.GetAllStudents());
    }


    [HttpPost]
    public ActionResult AddStudent(CreateStudentDto student) //Should return the created?
    {
        int id = _studentService.AddStudent(student);
        return CreatedAtAction(nameof(GetStudentById), new { id }, id);
    }


    [HttpPut] //Id in query here?
    public ActionResult UpdateStudent(int id, UpdateStudentDto student)
    {
        return _studentService.UpdateStudent(id, student) ? NoContent() : NotFound();
    }


    [HttpDelete]
    public ActionResult DeleteStudent(int id)
    {
        return _studentService.DeleteStudent(id) ? NoContent() : NotFound();
    }

}
