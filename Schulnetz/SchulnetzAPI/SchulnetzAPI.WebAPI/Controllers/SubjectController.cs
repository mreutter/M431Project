using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schulnetz.Shared.DTO.Subject;
using SchulnetzAPI.Services.Service;
using SchulnetzAPI.Services.Service.Abstract; //Custom Folder name

namespace SchulnetzAPI.WebAPI.Controllers; //Custom Path

[Route("api/[controller]")] //Custom Route
[ApiController]
/*[Authorize]*/
public class Subject : ControllerBase
{
    private readonly ISubjectService _subjectService;
    /// <summary>
    /// Constructor to enable the dependency injection of <see cref="SubjectService"/>.
    /// </summary>
    /// <param name="subjectService">The reference to the SubjectService.</param>
    public Subject(ISubjectService subjectService)
    {
        _subjectService = subjectService;
    }

    //Comments for all crud
    [HttpGet("{id}")]
    public ActionResult<SubjectDto?> GetSubjectById(int id)
    {
        SubjectDto? subjectService = _subjectService.GetSubjectById(id);
        return subjectService == null ? NotFound() : Ok(subjectService);
    }


    [HttpGet]
    public ActionResult<IEnumerable<SubjectDto>> GetAllSubjects()
    {
        return Ok(_subjectService.GetAllSubjects());
    }


    [HttpPost]
    public ActionResult AddSubject(CreateSubjectDto subject) //Should return the created?
    {
        int id = _subjectService.AddSubject(subject);
        return CreatedAtAction(nameof(GetSubjectById), new { id }, id);
    }


    [HttpPut] //Id in query here?
    public ActionResult UpdateSubject(int id, UpdateSubjectDto subject)
    {
        return _subjectService.UpdateSubject(id, subject) ? NoContent() : NotFound();
    }


    [HttpDelete]
    public ActionResult DeleteSubject(int id)
    {
        return _subjectService.DeleteSubject(id) ? NoContent() : NotFound();
    }

}
