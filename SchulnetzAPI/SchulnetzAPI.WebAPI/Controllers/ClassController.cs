using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchulnetzAPI.Services.DTO; //Optional Shared Path
using SchulnetzAPI.Services.Service; //Custom Folder name

namespace SchulnetzAPI.WebAPI.Controllers; //Custom Path

[Route("api/[controller]")] //Custom Route
[ApiController]
[Authorize]

public class Class : ControllerBase
{
    private readonly IClassService _classService;
    /// <summary>
    /// Constructor to enable the dependency injection of <see cref="ClassService"/>.
    /// </summary>
    /// <param name="classService">The reference to the ClassService.</param>
    public Class(IClassService classService)
    {
        _classService = classService;
    }

    //Comments for all crud
    [HttpGet("{id}")]
    public ActionResult<ClassDto?> GetClassById(int id)
    {
        ClassDto? classService = _classService.GetClassById(id);
        return classService == null ? NotFound() : Ok(classService);
    }


    [HttpGet]
    public ActionResult<IEnumerable<ClassDto>> GetAllClasss()
    {
        return Ok(_classService.GetAllClasss());
    }


    [HttpPost]
    public ActionResult AddClass(CreateClassDto class) //Should return the created?
    {
        int id = _classService.AddClass(class);
        return CreatedAtAction(nameof(GetClassById), new { id }, id);
    }


    [HttpPut] //Id in query here?
    public ActionResult UpdateClass(int id, UpdateClassDto class)
    {
        return _classService.UpdateClass(id, class) ? NoContent() : NotFound();
    }


    [HttpDelete]
    public ActionResult DeleteClass(int id)
    {
        return _classService.DeleteClass(id) ? NoContent() : NotFound();
    }

}
