using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schulnetz.Shared.DTO.SubjectExecution;
using SchulnetzAPI.Services.Service;
using SchulnetzAPI.Services.Service.Abstract; //Custom Folder name

namespace SchulnetzAPI.WebAPI.Controllers; //Custom Path

[Route("api/[controller]")] //Custom Route
[ApiController]
/*[Authorize]*/
public class SubjectExecution : ControllerBase
{
    private readonly ISubjectExecutionService _subjectExecutionService;
    /// <summary>
    /// Constructor to enable the dependency injection of <see cref="SubjectExecutionService"/>.
    /// </summary>
    /// <param name="subjectExecutionService">The reference to the SubjectExecutionService.</param>
    public SubjectExecution(ISubjectExecutionService subjectExecutionService)
    {
        _subjectExecutionService = subjectExecutionService;
    }

    //Comments for all crud
    [HttpGet("{id}")]
    public ActionResult<SubjectExecutionDto?> GetSubjectExecutionById(int id)
    {
        SubjectExecutionDto? subjectExecutionService = _subjectExecutionService.GetSubjectExecutionById(id);
        return subjectExecutionService == null ? NotFound() : Ok(subjectExecutionService);
    }


    [HttpGet]
    public ActionResult<IEnumerable<SubjectExecutionDto>> GetAllSubjectExecutions()
    {
        return Ok(_subjectExecutionService.GetAllSubjectExecutions());
    }


    [HttpPost]
    public ActionResult AddSubjectExecution(CreateSubjectExecutionDto subjectExecution) //Should return the created?
    {
        int id = _subjectExecutionService.AddSubjectExecution(subjectExecution);
        return CreatedAtAction(nameof(GetSubjectExecutionById), new { id }, id);
    }


    [HttpPut] //Id in query here?
    public ActionResult UpdateSubjectExecution(int id, UpdateSubjectExecutionDto subjectExecution)
    {
        return _subjectExecutionService.UpdateSubjectExecution(id, subjectExecution) ? NoContent() : NotFound();
    }


    [HttpDelete]
    public ActionResult DeleteSubjectExecution(int id)
    {
        return _subjectExecutionService.DeleteSubjectExecution(id) ? NoContent() : NotFound();
    }

    [HttpGet("ByTeacherId/{id}")]
    public ActionResult<IEnumerable<SubjectExecutionDto>> GetSubjectExecutionsByTeacherId(int id)
    {
        return Ok(_subjectExecutionService.GetSubjectExecutionsByTeacherId(id));
    }
}
