using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schulnetz.Shared.DTO.Teacher;
using SchulnetzAPI.Services.Service;
using SchulnetzAPI.Services.Service.Abstract; //Custom Folder name

namespace SchulnetzAPI.WebAPI.Controllers; //Custom Path

[Route("api/[controller]")] //Custom Route
[ApiController]
/*[Authorize]*/
public class Teacher : ControllerBase
{
    private readonly ITeacherService _teacherService;
    /// <summary>
    /// Constructor to enable the dependency injection of <see cref="TeacherService"/>.
    /// </summary>
    /// <param name="teacherService">The reference to the TeacherService.</param>
    public Teacher(ITeacherService teacherService)
    {
        _teacherService = teacherService;
    }

    //Comments for all crud
    [HttpGet("{id}")]
    public ActionResult<TeacherDto?> GetTeacherById(int id)
    {
        TeacherDto? teacherService = _teacherService.GetTeacherById(id);
        return teacherService == null ? NotFound() : Ok(teacherService);
    }


    [HttpGet]
    public ActionResult<IEnumerable<TeacherDto>> GetAllTeachers()
    {
        return Ok(_teacherService.GetAllTeachers());
    }


    [HttpPost]
    public ActionResult AddTeacher(CreateTeacherDto teacher) //Should return the created?
    {
        int id = _teacherService.AddTeacher(teacher);
        return CreatedAtAction(nameof(GetTeacherById), new { id }, id);
    }


    [HttpPut] //Id in query here?
    public ActionResult UpdateTeacher(int id, UpdateTeacherDto teacher)
    {
        return _teacherService.UpdateTeacher(id, teacher) ? NoContent() : NotFound();
    }


    [HttpDelete]
    public ActionResult DeleteTeacher(int id)
    {
        return _teacherService.DeleteTeacher(id) ? NoContent() : NotFound();
    }

}
