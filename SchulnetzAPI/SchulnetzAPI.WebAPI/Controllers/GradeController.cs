using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchulnetzAPI.Services.DTO; //Optional Shared Path
using SchulnetzAPI.Services.Service; //Custom Folder name

namespace SchulnetzAPI.WebAPI.Controllers; //Custom Path

[Route("api/[controller]")] //Custom Route
[ApiController]
/*[Authorize]*/
public class Grade : ControllerBase
{
    private readonly IGradeService _gradeService;
    /// <summary>
    /// Constructor to enable the dependency injection of <see cref="GradeService"/>.
    /// </summary>
    /// <param name="gradeService">The reference to the GradeService.</param>
    public Grade(IGradeService gradeService)
    {
        _gradeService = gradeService;
    }

    //Comments for all crud
    [HttpGet("{id}")]
    public ActionResult<GradeDto?> GetGradeById(int id)
    {
        GradeDto? gradeService = _gradeService.GetGradeById(id);
        return gradeService == null ? NotFound() : Ok(gradeService);
    }


    [HttpGet]
    public ActionResult<IEnumerable<GradeDto>> GetAllGrades()
    {
        return Ok(_gradeService.GetAllGrades());
    }


    [HttpPost]
    public ActionResult AddGrade(CreateGradeDto grade) //Should return the created?
    {
        int id = _gradeService.AddGrade(grade);
        return CreatedAtAction(nameof(GetGradeById), new { id }, id);
    }


    [HttpPut] //Id in query here?
    public ActionResult UpdateGrade(int id, UpdateGradeDto grade)
    {
        return _gradeService.UpdateGrade(id, grade) ? NoContent() : NotFound();
    }


    [HttpDelete]
    public ActionResult DeleteGrade(int id)
    {
        return _gradeService.DeleteGrade(id) ? NoContent() : NotFound();
    }

}
