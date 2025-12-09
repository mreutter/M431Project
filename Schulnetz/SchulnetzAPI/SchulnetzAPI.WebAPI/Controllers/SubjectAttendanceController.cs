using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schulnetz.Shared.DTO.SubjectAttendance;
using SchulnetzAPI.Services.Service;
using SchulnetzAPI.Services.Service.Abstract; //Custom Folder name

namespace SchulnetzAPI.WebAPI.Controllers; //Custom Path

[Route("api/[controller]")] //Custom Route
[ApiController]
/*[Authorize]*/
public class SubjectAttendance : ControllerBase
{
    private readonly ISubjectAttendanceService _subjectAttendanceService;
    /// <summary>
    /// Constructor to enable the dependency injection of <see cref="SubjectAttendanceService"/>.
    /// </summary>
    /// <param name="subjectAttendanceService">The reference to the SubjectAttendanceService.</param>
    public SubjectAttendance(ISubjectAttendanceService subjectAttendanceService)
    {
        _subjectAttendanceService = subjectAttendanceService;
    }

    //Comments for all crud
    [HttpGet("{id}")]
    public ActionResult<SubjectAttendanceDto?> GetSubjectAttendanceById(int id)
    {
        SubjectAttendanceDto? subjectAttendanceService = _subjectAttendanceService.GetSubjectAttendanceById(id);
        return subjectAttendanceService == null ? NotFound() : Ok(subjectAttendanceService);
    }


    [HttpGet]
    public ActionResult<IEnumerable<SubjectAttendanceDto>> GetAllSubjectAttendances()
    {
        return Ok(_subjectAttendanceService.GetAllSubjectAttendances());
    }


    [HttpPost]
    public ActionResult AddSubjectAttendance(CreateSubjectAttendanceDto subjectAttendance) //Should return the created?
    {
        int id = _subjectAttendanceService.AddSubjectAttendance(subjectAttendance);
        return CreatedAtAction(nameof(GetSubjectAttendanceById), new { id }, id);
    }


    [HttpPut] //Id in query here?
    public ActionResult UpdateSubjectAttendance(int id, UpdateSubjectAttendanceDto subjectAttendance)
    {
        return _subjectAttendanceService.UpdateSubjectAttendance(id, subjectAttendance) ? NoContent() : NotFound();
    }


    [HttpDelete]
    public ActionResult DeleteSubjectAttendance(int id)
    {
        return _subjectAttendanceService.DeleteSubjectAttendance(id) ? NoContent() : NotFound();
    }

}
