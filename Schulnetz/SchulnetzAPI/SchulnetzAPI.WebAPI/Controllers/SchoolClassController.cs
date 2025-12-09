using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schulnetz.Shared.DTO.SchoolClass;
using SchulnetzAPI.Services.Service;
using SchulnetzAPI.Services.Service.Abstract; //Custom Folder name

namespace SchulnetzAPI.WebAPI.Controllers; //Custom Path

[Route("api/[controller]")] //Custom Route
[ApiController]
/*[Authorize]*/
public class SchoolClass : ControllerBase
{
    private readonly ISchoolClassService _schoolClassService;
    /// <summary>
    /// Constructor to enable the dependency injection of <see cref="SchoolClassService"/>.
    /// </summary>
    /// <param name="schoolClassService">The reference to the SchoolClassService.</param>
    public SchoolClass(ISchoolClassService schoolClassService)
    {
        _schoolClassService = schoolClassService;
    }

    //Comments for all crud
    [HttpGet("{id}")]
    public ActionResult<SchoolClassDto?> GetSchoolClassById(int id)
    {
        SchoolClassDto? schoolClassService = _schoolClassService.GetSchoolClassById(id);
        return schoolClassService == null ? NotFound() : Ok(schoolClassService);
    }


    [HttpGet]
    public ActionResult<IEnumerable<SchoolClassDto>> GetAllSchoolClasss()
    {
        return Ok(_schoolClassService.GetAllSchoolClasss());
    }


    [HttpPost]
    public ActionResult AddSchoolClass(CreateSchoolClassDto schoolClass) //Should return the created?
    {
        int id = _schoolClassService.AddSchoolClass(schoolClass);
        return CreatedAtAction(nameof(GetSchoolClassById), new { id }, id);
    }


    [HttpPut] //Id in query here?
    public ActionResult UpdateSchoolClass(int id, UpdateSchoolClassDto schoolClass)
    {
        return _schoolClassService.UpdateSchoolClass(id, schoolClass) ? NoContent() : NotFound();
    }


    [HttpDelete]
    public ActionResult DeleteSchoolClass(int id)
    {
        return _schoolClassService.DeleteSchoolClass(id) ? NoContent() : NotFound();
    }

}
